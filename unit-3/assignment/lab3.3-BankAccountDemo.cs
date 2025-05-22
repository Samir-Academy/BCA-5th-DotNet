/*
Design a C# class named BankAccount to represent a bank account with the following members:
Data Members (Fields):
string depositorName - Name of the depositor
string accountNumber - Account number
string accountType - Type of account (e.g., Savings, Current)
double balance - Balance amount in the account
Methods:
AssignInitialValues(string name, string accNo, string type, double initialBalance) - Assign initial values to the data members.
Deposit(double amount) - Deposit an amount to the account and update the balance.
Withdraw(double amount) - Withdraw an amount after checking if sufficient balance is available. If not, display an error message.
Display() - Display the depositor's name and current balance.
*/
using System;

namespace BankAccountDemo
{
    class BankAccount
    {
        // Data members (fields)
        private string depositorName;
        private string accountNumber;
        private string accountType;
        private double balance;

        // Method to assign initial values
        public void AssignInitialValues(string name, string accNo, string type, double initialBalance)
        {
            depositorName = name;
            accountNumber = accNo;
            accountType = type;
            balance = initialBalance;
        }

        // Method to deposit amount
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Amount {amount} deposited successfully.");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }

        // Method to withdraw amount after balance check
        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance! Withdrawal failed.");
            }
            else if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Amount {amount} withdrawn successfully.");
            }
        }

        // Method to display depositor name and balance
        public void Display()
        {
            Console.WriteLine($"Depositor Name: {depositorName}");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Balance: {balance}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         BankAccount account = new BankAccount();

    //         // Assign initial values
    //         account.AssignInitialValues("Samir Acharya", "1234567890", "Savings", 10000);

    //         // Display initial details
    //         Console.WriteLine("Initial Account Details:");
    //         account.Display();
    //         Console.WriteLine();

    //         // Deposit amount
    //         account.Deposit(5000);

    //         // Withdraw amount
    //         account.Withdraw(3000);

    //         // Attempt to withdraw more than balance
    //         account.Withdraw(15000);

    //         // Display final details
    //         Console.WriteLine("\nFinal Account Details:");
    //         account.Display();
    //     }
    // }
}
