/*
WAP in C# to demonstrate the use of GetType and typeof operator.
Consider an Employee Management System where you want to identify the types of objects during runtime and at compile time.
Create a class Employee.
Use typeof(Employee) to get the type at compile time.
Create an object of Employee and use obj.GetType() to get the type at runtime.
Display both results to show the difference in usage.
*/

using System;

namespace TypeDemo
{
    class Employee
    {
        public string Name;
        public int ID;

        public Employee(string name, int id)
        {
            Name = name;
            ID = id;
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Using typeof operator (compile-time)
    //         Type employeeType = typeof(Employee);
    //         Console.WriteLine($"Using typeof: {employeeType}");

    //         // Creating an object and using GetType (runtime)
    //         Employee emp = new Employee("Samir", 101);
    //         Type runtimeType = emp.GetType();
    //         Console.WriteLine($"Using GetType(): {runtimeType}");
    //     }
    // }
}
