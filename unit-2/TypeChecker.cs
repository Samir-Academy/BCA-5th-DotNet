public static class TypeChecker
{
    public static void CheckInputType(string input)
    {
        // Check if input is a single character
        if (input.Length == 1)
        {
            if (char.TryParse(input, out char charResult))
            {
                Console.WriteLine("Input is a Character.");
            }
        }

        // Check if input is a valid integer
        else if (int.TryParse(input, out int intResult))
        {
            Console.WriteLine("Input is an Integer.");
        }
        
        // Check if input is a valid decimal
        else if (decimal.TryParse(input, out decimal decimalResult))
        {
            Console.WriteLine("Input is a Decimal.");
        }
        
        // Otherwise, treat input as a string
        else
        {
            Console.WriteLine("Input is a String.");
        }
    }
}
