using System;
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

    public void SetDuration()
    {
        Console.Write("How long, in seconds, would you like for your session? ");
        int seconds;
        while (!int.TryParse(Console.ReadLine(), out seconds) || seconds <= 0)
        {
            Console.Write("Please enter a valid positive number of seconds: ");
        }
        _duration = seconds;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        SetDuration();

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(2);

        Console.WriteLine();
        Console.WriteLine($"You have completed the {_name} for {_duration} seconds.");
        ShowSpinner(3);
    }

    protected void RecordSession()
    {
        _completedSessions++;
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {_name} | {_duration}s";
        File.AppendAllText(LogFilePath, entry + Environment.NewLine);
    }

    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };

        for (int i = 0; i < seconds; i++)
        {
            foreach (string frame in frames)
            {
                Console.Write(frame);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            string digits = i.ToString();
            Console.Write(digits);
            Thread.Sleep(1000);

            string clear = new string('\b', digits.Length)
                         + new string(' ', digits.Length)
                         + new string('\b', digits.Length);
            Console.Write(clear);
        }
    }
}