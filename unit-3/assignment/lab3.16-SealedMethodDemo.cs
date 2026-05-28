/*
WAP in C# to signify that the sealed method can’t be overridden.
Consider a Banking System.
The base class Account contains a field AccountNumber and a virtual method CalculateInterest().
The derived class FixedDepositAccount overrides CalculateInterest() and marks it as sealed so no further overrides are allowed.
Attempting to override the sealed method in any further subclass will cause a compile-time error.
In the Main() method, demonstrate calling the sealed method from an object of the derived class.
*/
using System;

namespace SealedMethodDemo
{
    // Base class
    class Account
    {
        public string AccountNumber;

        public Account(string accNumber)
        {
            AccountNumber = accNumber;
        }

        public virtual void CalculateInterest()
        {
            Console.WriteLine("Calculating interest in base Account class.");
        }
    }

    // Derived class overriding and sealing the method
    class FixedDepositAccount : Account
    {
        public FixedDepositAccount(string accNumber) : base(accNumber) { }

        public sealed override void CalculateInterest()
        {
            Console.WriteLine("Calculating fixed deposit interest with sealed method.");
        }
    }

    // Further derived class attempting to override sealed method (will cause compile-time error)
    /*
    class SpecialFixedDepositAccount : FixedDepositAccount
    {
        public SpecialFixedDepositAccount(string accNumber) : base(accNumber) { }

        // This override is NOT allowed and will cause error
        public override void CalculateInterest()
        {
            Console.WriteLine("Attempting to override sealed method.");
        }
    }
    */

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         FixedDepositAccount fdAccount = new FixedDepositAccount("FD12345");
    //         fdAccount.CalculateInterest();

    //         Console.WriteLine("\nAttempting to override a sealed method results in compile-time error.");
    //     }
    // }
}
