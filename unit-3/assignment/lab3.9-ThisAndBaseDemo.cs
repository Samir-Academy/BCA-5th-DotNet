/*
WAP in C# to demonstrate the use of the “this” and “base” keywords.
Consider a scenario of a simple School Management System.
The base class Person contains fields Name and Age, and a constructor to initialize them. It also has a method DisplayInfo() to display the details.
The derived class Student inherits from Person, and adds a field StudentID. It uses the base keyword to call the constructor of the Person class and the “this” keyword to refer to its own field.
In the Main() method, create a Student object and call DisplayInfo() to demonstrate both this and base.
*/

using System;

namespace ThisAndBaseDemo
{
    // Base class
    class Person
    {
        public string Name;
        public int Age;

        public Person(string name, int age)
        {
            this.Name = name;  // 'this' refers to the current instance
            this.Age = age;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    // Derived class
    class Student : Person
    {
        public int StudentID;

        public Student(string name, int age, int studentID) : base(name, age) // 'base' calls parent constructor
        {
            this.StudentID = studentID; // 'this' refers to current instance field
        }

        public void DisplayStudentInfo()
        {
            base.DisplayInfo();  // calling base class method
            Console.WriteLine($"Student ID: {this.StudentID}"); // using 'this' explicitly
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== School Management System ===\n");

    //         Student student = new Student("Rita Sharma", 20, 12345);
    //         student.DisplayStudentInfo();

    //         Console.WriteLine("\nDemonstration of 'this' and 'base' keywords completed.");
    //     }
    // }
}
