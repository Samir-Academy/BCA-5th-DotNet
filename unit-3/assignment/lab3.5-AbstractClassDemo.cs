/*
Write a C# program to demonstrate the use of an abstract class.
Hint: Imagine a payment processing system where different payment methods (like Credit Card, PayPal, and Bank Transfer) share some common behavior but have their own specific implementations.
Define an abstract class named Payment that declares an abstract method ProcessPayment().
Then, create derived classes such as CreditCardPayment, PayPalPayment, and BankTransferPayment that implement the abstract method with specific logic.
In the Main() method, instantiate objects of these derived classes and call their ProcessPayment() methods to demonstrate polymorphism and abstraction.
*/

using System;

namespace AbstractClassDemo
{
    // Abstract base class
    abstract class Payment
    {
        public double Amount { get; set; }

        public Payment(double amount)
        {
            Amount = amount;
        }

        // Abstract method to be implemented by derived classes
        public abstract void ProcessPayment();
    }

    // Derived class for Credit Card Payment
    class CreditCardPayment : Payment
    {
        public string CardNumber { get; set; }

        public CreditCardPayment(double amount, string cardNumber) : base(amount)
        {
            CardNumber = cardNumber;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing credit card payment of ${Amount} using card number ending with {CardNumber[^4..]}.");
            // Additional logic like validating card, charging, etc.
        }
    }

    // Derived class for PayPal Payment
    class PayPalPayment : Payment
    {
        public string Email { get; set; }

        public PayPalPayment(double amount, string email) : base(amount)
        {
            Email = email;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing PayPal payment of ${Amount} from account {Email}.");
            // Additional PayPal-specific logic
        }
    }

    // Derived class for Bank Transfer Payment
    class BankTransferPayment : Payment
    {
        public string BankAccount { get; set; }

        public BankTransferPayment(double amount, string bankAccount) : base(amount)
        {
            BankAccount = bankAccount;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing bank transfer of ${Amount} from account {BankAccount}.");
            // Bank transfer specific logic
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Payment Processing System ===\n");

    //         Payment payment1 = new CreditCardPayment(250.00, "1234567890123456");
    //         Payment payment2 = new PayPalPayment(99.99, "user@example.com");
    //         Payment payment3 = new BankTransferPayment(1500.50, "9876543210");

    //         payment1.ProcessPayment();
    //         payment2.ProcessPayment();
    //         payment3.ProcessPayment();

    //         Console.WriteLine("\nAll payments processed successfully.");
    //     }
    // }
}
