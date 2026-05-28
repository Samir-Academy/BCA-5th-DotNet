class Vechicle
{
    public static void Search()
    {
        string[] vehicles = { "Car", "Bus", "Bike", "Truck", "Scooter" };  // Example list of vehicles

        Console.WriteLine("Enter vehicle name to search: ");
        string searchValue = Console.ReadLine();
        bool found = false;
        foreach (string vehicle in vehicles)
        {
            if (vehicle.Equals(searchValue, StringComparison.OrdinalIgnoreCase))
            {
                found = true;
                break;
            }
        }
        if (found)
            Console.WriteLine($"{searchValue} found in the list!");
        else
            Console.WriteLine($"{searchValue} not found in the list.");
    }
}
