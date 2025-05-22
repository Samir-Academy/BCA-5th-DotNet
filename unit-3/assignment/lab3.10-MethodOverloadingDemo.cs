/*

WAP in C# to demonstrate method overloading.
Consider a simple Banking System where a class BankAccount provides methods to deposit money. The class BankAccount contains a field Balance. It defines an overloaded method Deposit():
One version takes a single double amount and adds it to the balance.
Another version takes a double amount and a string description, adds the amount to the balance, and prints the transaction description.
In the Main() method, create an object of BankAccount and call both versions of the Deposit() method to demonstrate method overloading.

*/
using System;

namespace MethodOverloadingDemo
{
    class BankAccount
    {
        public double Balance;

        public BankAccount(double initialBalance)
        {
            Balance = initialBalance;
        }

        // Method 1: Deposit with amount only
        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. New Balance: {Balance:C}");
        }

        // Method 2: Deposit with amount and description
        public void Deposit(double amount, string description)
        {
            Balance += amount;
            Console.WriteLine($"Deposited: {amount:C}. Description: {description}. New Balance: {Balance:C}");
        }
    }

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Console.WriteLine("=== Bank Account Transaction Demo ===\n");

//             BankAccount account = new BankAccount(1000.00);

//             account.Deposit(500.00); // Calls first overload
//             account.Deposit(200.00, "Salary Credit"); // Calls second overload

//             Console.WriteLine("\nMethod overloading demonstrated successfully.");
//         }
//     }
}
