/*
WAP in C# to demonstrate the use of a sealed class and show that attempting to inherit from it generates a compile-time error.
Consider a Utility class in a software system that contains general-purpose helper methods such as logging and messaging.
Define a sealed class named Utility with methods like ShowMessage() and Log().
Attempt to create another class that tries to inherit from Utility. This should generate a compile-time error, indicating that sealed classes cannot be inherited.
In the Main() method, create an object of the Utility class and call its methods.
*/

using System;

namespace SealedClassDemo
{
    // Sealed Utility class
    sealed class Utility
    {
        public void ShowMessage()
        {
            Console.WriteLine("Showing message from Utility class.");
        }

        public void Log()
        {
            Console.WriteLine("Logging information in Utility class.");
        }
    }

    // Uncommenting the below class will cause a compile-time error
    /*
    class ExtendedUtility : Utility
    {
        // This class cannot inherit from sealed class Utility
    }
    */

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Utility util = new Utility();
    //         util.ShowMessage();
    //         util.Log();
    //     }
    // }
}
