using System;

/*
 * Exceeding Requirements:
 * 1. Non-repeating reflection questions: ReflectionActivity shuffles questions into a pool and
 *    cycles through every question before repeating any question in that session.
 * 2. Session tracking & persistent log file: Activity tracks completed sessions during the run
 *    and appends timestamps, activity names, and durations to mindfulness_log.txt via RecordSession().
 * 3. Remaining-time aware pacing: Breathing and reflection pauses adjust to the remaining session
 *    time so the program stays close to the requested duration.
 */
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Completed sessions this run: {Activity.CompletedSessions}");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
            }
            else if (choice == "2")
            {
                ReflectionActivity reflection = new ReflectionActivity();
                reflection.Run();
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
            }
            else if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine($"Total sessions completed this run: {Activity.CompletedSessions}");
                break;
            }
        }
    }
}