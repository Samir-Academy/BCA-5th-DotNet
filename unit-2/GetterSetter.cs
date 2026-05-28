public class Account
{
    public decimal Balance { get; private set; }

    public Account(decimal initial)
    {
        Balance = initial;
    }

    public void Deposit(decimal amount)
    {
        Balance += amount; // can modify internally
    }
}

// public class Person
// {
//     // Automatic properties
//     public string Name { get; set; }
//     public int Age { get; set; }
// }

// class Program
// {
//     static void Main()
//     {
//         var p = new Person { Name = "Samir", Age = 27 };
//         Console.WriteLine($"{p.Name} is {p.Age} years old.");
//     }
// }