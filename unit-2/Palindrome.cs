using System;

class Palindrome
{
    public static void Check()
    {
        Console.Write("Enter a string to check if it is a palindrome: ");
        string input = Console.ReadLine();
        string reversed = new string(input.Reverse().ToArray());
        
        if (input.Equals(reversed, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(input+" is a palindrome.");
        }
        else
        {
            Console.WriteLine("The string is not a palindrome.");
        }
    }
}
