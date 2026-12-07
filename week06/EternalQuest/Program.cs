using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

// Exceeding Requirements Notes:
// 1. Added NegativeGoal so users can track habits/setbacks that deduct points (clamped at 0 so score never drops below zero).
// 2. Added a Level & Rank progression system that calculates the player's current level and quest title from their score.
// 3. Added a spinner animation helper and input validation to keep console interaction smooth.

class Program
{
    private static List<Goal> _goals = new List<Goal>();
    private static int _score = 0;

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerStatus();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    Console.WriteLine("Keep progressing on your quest. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please enter a valid option (1-6).");
                    break;
            }
        }
    }

    private static void DisplayPlayerStatus()
    {
        int level = (_score / 500) + 1;
        string title = level switch
        {
            1 => "Initiate Seeker",
            2 => "Pathfinder",
            3 => "Steadfast Disciple",
            4 => "Quest Champion",
            _ => "Eternal Guardian"
        };

        Console.WriteLine($"You have {_score} points. | Level {level} ({title})");
    }

    private static void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Penalty)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        int points = ReadInt("What is the amount of points associated with this goal? ");

        switch (typeChoice)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                Console.WriteLine("Simple goal created.");
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                Console.WriteLine("Eternal goal created.");
                break;
            case "3":
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                Console.WriteLine("Checklist goal created.");
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                Console.WriteLine("Negative goal created.");
                break;
            default:
                Console.WriteLine("Invalid goal type. Goal was not created.");
                break;
        }
    }

    private static void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals found yet. Create a goal or load a saved file.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private static void SaveGoals()
    {
        Console.Write("What is the filename for the goal file (e.g., goals.txt)? ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = "goals.txt";
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        ShowSpinner("Saving goals");
        Console.WriteLine($"Saved {_goals.Count} goal(s) to '{filename}'.");
    }

    private static void LoadGoals()
    {
        Console.Write("What is the filename for the goal file (e.g., goals.txt)? ");
        string filename = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = "goals.txt";
        }

        if (!File.Exists(filename))
        {
            Console.WriteLine($"File '{filename}' was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The selected file is empty.");
            return;
        }

        int.TryParse(lines[0], out int loadedScore);
        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            int colonIndex = line.IndexOf(':');
            if (colonIndex <= 0)
            {
                continue;
            }

            string goalType = line.Substring(0, colonIndex);
            string details = line.Substring(colonIndex + 1);
            string[] parts = details.Split(',');

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);
                loadedGoals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (goalType == "EternalGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                loadedGoals.Add(new EternalGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int bonus = int.Parse(parts[3]);
                int amountCompleted = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                loadedGoals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
            else if (goalType == "NegativeGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string description = parts[1];
                int penaltyPoints = int.Parse(parts[2]);
                loadedGoals.Add(new NegativeGoal(name, description, penaltyPoints));
            }
        }

        _score = loadedScore;
        _goals = loadedGoals;

        ShowSpinner("Loading goals");
        Console.WriteLine($"Loaded {_goals.Count} goal(s) with {_score} points.");
    }

    private static void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].Name}");
        }

        int goalNumber = ReadInt("Which goal did you accomplish? ");
        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[goalNumber - 1];
        int delta = selectedGoal.RecordEvent();
        _score = Math.Max(0, _score + delta);
        Console.WriteLine($"Current score: {_score} points.");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    private static void ShowSpinner(string message)
    {
        char[] frames = { '|', '/', '-', '\\' };
        Console.Write($"{message} ");
        for (int i = 0; i < 8; i++)
        {
            Console.Write(frames[i % frames.Length]);
            Thread.Sleep(90);
            Console.Write("\b");
        }
        Console.WriteLine();
    }
}