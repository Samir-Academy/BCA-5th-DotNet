/*
Write a C# program to define a class named Person and demonstrate constructor overloading using real-life use cases.
Hint: In many systems (e.g., HR systems, user registration platforms, health apps), users may be registered with different sets of information. Implement a Person class with overloaded constructors that allow object creation with:
Name
Name and age
Name, age, and address
*/
using System;

namespace ConstructorOverloadingDemo
{
    class Person
    {
        private string name;
        private int age;
        private string address;

        // Constructor 1: Name only
        public Person(string name)
        {
            this.name = name;
            Console.WriteLine($"Person created with name: {name}");
        }

        // Constructor 2: Name and age
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
            Console.WriteLine($"Person created with name: {name}, age: {age}");
        }

        // Constructor 3: Name, age, and address
        public Person(string name, int age, string address)
        {
            this.name = name;
            this.age = age;
            this.address = address;
            Console.WriteLine($"Person created with name: {name}, age: {age}, address: {address}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Person Registration ===\n");

    //         // Creating person with different levels of detail
    //         Person person1 = new Person("Ramesh");
    //         Person person2 = new Person("Sita", 25);
    //         Person person3 = new Person("Hari", 30, "Kathmandu, Nepal");

    //         Console.WriteLine("\nPerson objects created using overloaded constructors.");
    //     }
    // }
}
