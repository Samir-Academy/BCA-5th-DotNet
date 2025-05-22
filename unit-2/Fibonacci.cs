using System;

class Fibonacci
{
    public static void Generate()
    {
        Console.Write("Enter the number of Fibonacci terms: ");
        string input = Console.ReadLine();
        
        if (int.TryParse(input, out int n) && n > 0)
        {
            int first = 0, second = 1, next;
            
            Console.WriteLine("Fibonacci Series:");
            for (int i = 0; i < n; i++)
            {
                Console.Write(first + " ");
                next = first + second;
                first = second;
                second = next;
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a positive integer.");
        }
    }
}