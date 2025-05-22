/*
WAP in C# to demonstrate the access modifiers like public, private, protected, internal and  protected internal.
Consider a Banking System where:
Account is the base class with fields and methods using various access modifiers to show what can and cannot be accessed from within and outside the class or assembly.
A derived class SavingsAccount tries to access protected and protected internal members.
The Main() method tests what is accessible from outside the class.
*/
using System;

namespace AccessModifierDemo
{
    public class Account
    {
        public string accountHolderName = "Samir";            // Public: Accessible anywhere
        private double balance = 1000.00;                     // Private: Accessible only within this class
        protected string accountType = "Savings";            // Protected: Accessible within this class and derived classes
        internal string bankBranch = "Kathmandu";            // Internal: Accessible within same assembly
        protected internal string bankName = "Global Bank";  // Protected Internal: Accessible in same assembly or derived classes

        public void ShowPublic()
        {
            Console.WriteLine($"Account Holder: {accountHolderName}");
        }

        private void ShowPrivate()
        {
            Console.WriteLine($"Balance: {balance}");
        }

        protected void ShowProtected()
        {
            Console.WriteLine($"Account Type: {accountType}");
        }

        internal void ShowInternal()
        {
            Console.WriteLine($"Branch: {bankBranch}");
        }

        protected internal void ShowProtectedInternal()
        {
            Console.WriteLine($"Bank Name: {bankName}");
        }
    }

    public class SavingsAccount : Account
    {
        public void AccessProtectedMembers()
        {
            Console.WriteLine("\n-- Accessing from derived class --");
            Console.WriteLine($"Account Type (protected): {accountType}");
            Console.WriteLine($"Bank Name (protected internal): {bankName}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Account acc = new Account();
    //         acc.ShowPublic();              // Allowed
    //         // acc.ShowPrivate();         // Not allowed
    //         // acc.ShowProtected();       // Not allowed
    //         acc.ShowInternal();           // Allowed (same assembly)
    //         acc.ShowProtectedInternal();  // Allowed (same assembly)

    //         SavingsAccount savings = new SavingsAccount();
    //         savings.AccessProtectedMembers(); // Accesses protected & protected internal
    //     }
    // }
}
