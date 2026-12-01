using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
      
      List<int> numbers = new List<int>();
      int answer = 1;
      int sum = 0;
     
      
   Console.WriteLine("Enter a list of numbers, type 0 when finished.");
       
       while (answer !=0)
    {
       Console.Write("\nEnter number: ");
       answer=int.Parse(Console.ReadLine());

      if (answer !=0)
       numbers.Add(answer);
       
    }

  foreach(int number in numbers)
    {
      sum = sum + number;
    }

   int max = numbers[0];
    foreach (int number in numbers)
    {
      if (number > max)

    max = number;
    }  

    double average = (double)sum/numbers.Count;

    Console.WriteLine($"The sum is {sum}");
    Console.WriteLine($"The average is {average}");
    Console.WriteLine($"The maximum is {max}");

    }
}


