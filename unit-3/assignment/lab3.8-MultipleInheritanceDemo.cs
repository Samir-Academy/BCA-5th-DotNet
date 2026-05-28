/*
WAP in C# to demonstrate multiple inheritance using a class and an interface.
Consider a scenario where a SmartPrinter functions both as a machine and as a scanner.
The class Machine contains a field Brand and a method Start() to display that the machine has started.
The interface IScanner declares a method ScanDocument().
The class SmartPrinter inherits from Machine and implements the IScanner interface, and defines the method ScanDocument().
In the Main() method, create an object of SmartPrinter, set the brand, and call both Start() and ScanDocument() methods to demonstrate multiple inheritance.
*/

using System;

namespace MultipleInheritanceDemo
{
    // Base class
    class Machine
    {
        public string Brand;

        public Machine(string brand)
        {
            Brand = brand;
        }

        public void Start()
        {
            Console.WriteLine($"{Brand} machine is starting...");
        }
    }

    // Interface
    interface IScanner
    {
        void ScanDocument();
    }

    // Derived class that inherits from Machine and implements IScanner
    class SmartPrinter : Machine, IScanner
    {
        public SmartPrinter(string brand) : base(brand)
        {
        }

        public void ScanDocument()
        {
            Console.WriteLine($"{Brand} is scanning a document...");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Smart Printer Demo ===\n");

    //         SmartPrinter printer = new SmartPrinter("Canon");

    //         printer.Start();            // From Machine class
    //         printer.ScanDocument();     // From IScanner interface

    //         Console.WriteLine("\nMultiple inheritance using class and interface demonstrated successfully.");
    //     }
    // }
}
