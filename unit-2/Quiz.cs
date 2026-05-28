using System;

class Quiz
{
    public static void GuessDistricts()
    {
        int correctAnswer = 77;
        int userGuess;
        
        Console.WriteLine("How many districts does Nepal have?");
        
        do
        {
            Console.Write("Enter your answer: ");
            string input = Console.ReadLine();
            
            if (!int.TryParse(input, out userGuess))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }
            
            if (userGuess != correctAnswer)
            {
                Console.WriteLine("Wrong answer, try again!");
            }
        }
        while (userGuess != correctAnswer);
        
        Console.WriteLine("Correct! Nepal has 77 districts.");
    }
}
