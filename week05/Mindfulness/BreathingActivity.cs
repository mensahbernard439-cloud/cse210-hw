using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = Math.Max(1, (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds));
            int stepDuration = Math.Min(breatheIn ? 4 : 6, remainingSeconds);

            Console.WriteLine();
            Console.Write(breatheIn ? "Breathe in... " : "Breathe out... ");
            ShowCountDown(stepDuration);
            Console.WriteLine();

            breatheIn = !breatheIn;
        }

        RecordSession();
        DisplayEndingMessage();
    }
}