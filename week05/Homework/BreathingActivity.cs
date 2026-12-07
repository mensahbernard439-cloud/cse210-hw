using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetDuration();
        int elapsedTime = 0;

        Console.WriteLine();

        while (elapsedTime < duration)
        {
            int inhaleSeconds = Math.Min(5, duration - elapsedTime);
            Console.Write("Breathe in...");
            ShowCountDown(inhaleSeconds);
            elapsedTime += inhaleSeconds;
            Console.WriteLine();

            if (elapsedTime >= duration)
            {
                break;
            }

            int exhaleSeconds = Math.Min(5, duration - elapsedTime);
            Console.Write("Breathe out...");
            ShowCountDown(exhaleSeconds);
            elapsedTime += exhaleSeconds;
            Console.WriteLine();
        }

        RecordSession();
        DisplayEndingMessage();
    }
}