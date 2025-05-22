using System;

public static class NumberUtility
{
    public static bool IsEven(int num)
    {
        return num % 2 == 0;
    }
    // {
    //     Console.Write("Enter an integer: ");
    //     string input = Console.ReadLine();

    //     if (int.TryParse(input, out int number))
    //     {
    //         if (number % 2 == 0)
    //         {
    //             Console.WriteLine($"{number} is Even.");
    //         }
    //         else
    //         {
    //             Console.WriteLine($"{number} is Odd.");
    //         }
    //     }
    //     else
    //     {
    //         Console.WriteLine("Invalid input! Please enter a valid integer.");
    //     }
    // }
}
