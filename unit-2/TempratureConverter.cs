class TemperatureConverter
{
    public static void Convert()
    {
        Console.Write("Enter temperature value: ");
        string input = Console.ReadLine();
        
        if (double.TryParse(input, out double temp))
        {
            Console.Write("Enter the unit (C for Celsius, F for Fahrenheit, K for Kelvin): ");
            string unit = Console.ReadLine().ToUpper();
            
            switch (unit)
            {
                case "C":
                    Console.WriteLine($"{temp}°C = {temp * 9 / 5 + 32}°F = {temp + 273.15}K");
                    break;
                case "F":
                    Console.WriteLine($"{temp}°F = {(temp - 32) * 5 / 9}°C = {(temp - 32) * 5 / 9 + 273.15}K");
                    break;
                case "K":
                    Console.WriteLine($"{temp}K = {temp - 273.15}°C = {(temp - 273.15) * 9 / 5 + 32}°F");
                    break;
                default:
                    Console.WriteLine("Invalid unit. Please enter C, F, or K.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid temperature value. Please enter a numeric value.");
        }
    }
}
