using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private static int _completedSessions = 0;
    private static readonly string LogFilePath = "mindfulness_log.txt";

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public static int CompletedSessions => _completedSessions;

    protected int Duration => _duration;

    protected void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        int seconds = 0;
        while (seconds <= 0)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string input = Console.ReadLine() ?? "";
            if (!int.TryParse(input, out seconds) || seconds <= 0)
            {
                Console.WriteLine("Please enter a positive whole number of seconds.");
                seconds = 0;
            }
        }

        _duration = seconds;

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
        Console.WriteLine();
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }

    protected void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[index]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index = (index + 1) % frames.Length;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            string label = i.ToString();
            Console.Write(label);
            Thread.Sleep(1000);

            for (int c = 0; c < label.Length; c++)
            {
                Console.Write("\b \b");
            }
        }
    }

    protected void RecordSession()
    {
        _completedSessions++;
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {_name} | {_duration}s";

        try
        {
            File.AppendAllText(LogFilePath, entry + Environment.NewLine);
        }
        catch (IOException)
        {
            // Ignore file lock/write issues so the session still completes cleanly
        }
    }

    protected static List<string> CreateShuffledPool(IEnumerable<string> source, Random rng)
    {
        List<string> pool = new List<string>(source);
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            string temp = pool[i];
            pool[i] = pool[j];
            pool[j] = temp;
        }
        return pool;
    }
}