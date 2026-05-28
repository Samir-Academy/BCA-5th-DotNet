/*
WAP in C# to demonstrate upcasting and downcasting using inheritance i.e superclass and subclass.
Consider a Hospital Management System.
The base class Person contains a field Name and a method ShowBasicInfo() that displays the person's name.
The derived class Doctor inherits from Person and adds a field Specialization and a method ShowDoctorInfo() that displays the specialization.
In the Main() method:
Perform upcasting by assigning a Doctor object to a Person reference and call the base class method.
Then perform downcasting by converting the Person reference back to a Doctor and call the derived class method.
*/
using System;

namespace UpcastingDowncastingDemo
{
    // Base class
    class Person
    {
        public string Name;

        public Person(string name)
        {
            Name = name;
        }

        public void ShowBasicInfo()
        {
            Console.WriteLine($"Person Name: {Name}");
        }
    }

    // Derived class
    class Doctor : Person
    {
        public string Specialization;

        public Doctor(string name, string specialization) : base(name)
        {
            Specialization = specialization;
        }

        public void ShowDoctorInfo()
        {
            Console.WriteLine($"Doctor Name: {Name}, Specialization: {Specialization}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Upcasting and Downcasting Demo ===\n");

    //         // Create Doctor object
    //         Doctor doc = new Doctor("Dr. Anjali Sharma", "Cardiology");

    //         // Upcasting: Doctor -> Person
    //         Person personRef = doc;
    //         Console.WriteLine("Upcasting:");
    //         personRef.ShowBasicInfo();  // Only Person methods accessible

    //         // Downcasting: Person -> Doctor
    //         Doctor downcastedDoc = (Doctor)personRef;
    //         Console.WriteLine("\nDowncasting:");
    //         downcastedDoc.ShowDoctorInfo();  // Doctor methods now accessible

    //         Console.WriteLine("\nUpcasting and Downcasting demonstrated successfully.");
    //     }
    // }
}
