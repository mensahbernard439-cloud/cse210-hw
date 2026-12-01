using System;
using System.IO;
using System.Threading;

// Exceeds requirements:
// 1. Non-repeating random questions in ReflectionActivity until all are used.
// 2. Session activity counter and persistent log file (mindfulness_log.txt).
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine($"Completed sessions this run: {Activity.CompletedSessions}");
            Console.WriteLine();
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflection Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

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
                if (File.Exists("mindfulness_log.txt"))
                {
                    Console.WriteLine($"Log saved to: {Path.GetFullPath("mindfulness_log.txt")}");
                }
                Console.WriteLine("Thank you for using the Mindfulness Program. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
                Thread.Sleep(2000);
            }
        }
    }
}