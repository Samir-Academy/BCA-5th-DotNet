using System;
using System.Collections.Generic;
using System.Linq;

class LinqJoin {
    public static void invoke()
    {
        List<string> names = new List<string>() { "ram", "shyam", "hari" , "krishna"};
        List<string> addresses = new List<string>() { "banepa", "kathmandu", "bhaktapur", "kavre" };

        // Use LINQ to join the two lists
        var joinedList = names.Zip(addresses, (name, addr) => new { Name = name, Address = addr });

        foreach (var item  in joinedList)
        {
            Console.WriteLine($"Name: {item.Name}, Address: {item.Address}");
        }
    }
}
