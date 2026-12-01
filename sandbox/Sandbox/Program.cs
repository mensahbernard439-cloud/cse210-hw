using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! Ben");
        

    int guess = 0;
    Random number;
    number = new Random();

    int secretNumber = number.Next(1, 101);
    int guessCount = 0;
    


    while (guess != secretNumber)
    {
        Console.Write("\nWhat is your guess? ");
         guess = int.Parse(Console.ReadLine());

         guessCount++;
        
            if (guess < secretNumber)
                {
                    Console.WriteLine("Higher");
                }
            
            else if (guess > secretNumber)
                {
                    Console.WriteLine("Lower");
                }

            else
                {
                    Console.WriteLine("You guessed it right!");
                }

    }
          
    }
    
}
