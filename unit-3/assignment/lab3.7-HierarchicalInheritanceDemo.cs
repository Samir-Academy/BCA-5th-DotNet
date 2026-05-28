/*
WAP in C# to demonstrate hierarchical inheritance.
Scenario: Consider a company where:
The base class Employee has fields EmployeeID and Name, and a method DisplayEmployeeInfo().
The derived class Manager inherits from Employee, adds a field Department, and a method DisplayManagerInfo().
The derived class Developer inherits from Employee, adds a field ProgrammingLanguage, and a method DisplayDeveloperInfo().
*/

using System;

namespace HierarchicalInheritanceDemo
{
    // Base class
    class Employee
    {
        public int EmployeeID;
        public string Name;

        public Employee(int employeeID, string name)
        {
            EmployeeID = employeeID;
            Name = name;
        }

        public void DisplayEmployeeInfo()
        {
            Console.WriteLine($"Employee ID: {EmployeeID}, Name: {Name}");
        }
    }

    // Derived class Manager
    class Manager : Employee
    {
        public string Department;

        public Manager(int employeeID, string name, string department)
            : base(employeeID, name)
        {
            Department = department;
        }

        public void DisplayManagerInfo()
        {
            Console.WriteLine($"Department: {Department}");
        }
    }

    // Derived class Developer
    class Developer : Employee
    {
        public string ProgrammingLanguage;

        public Developer(int employeeID, string name, string programmingLanguage)
            : base(employeeID, name)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public void DisplayDeveloperInfo()
        {
            Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Company Employees ===\n");

    //         Manager manager = new Manager(101, "Alice", "Sales");
    //         Developer developer = new Developer(102, "Bob", "C#");

    //         manager.DisplayEmployeeInfo();
    //         manager.DisplayManagerInfo();

    //         Console.WriteLine();

    //         developer.DisplayEmployeeInfo();
    //         developer.DisplayDeveloperInfo();

    //         Console.WriteLine("\nHierarchical inheritance demonstrated successfully.");
    //     }
    // }
}
