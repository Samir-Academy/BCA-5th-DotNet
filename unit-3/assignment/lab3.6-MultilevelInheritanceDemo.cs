/*
Write a C# program to demonstrate multilevel inheritance.
Scenario: Consider a vehicle management system where:
The base class Vehicle contains common fields like Make and Model, and a method DisplayInfo() to show these details.
The derived class Car inherits from Vehicle, adds the field NumberOfDoors, and a method DisplayCarInfo() to show the number of doors.
Another derived class ElectricCar inherits from Car, adds the field BatteryCapacity, and a method DisplayElectricCarInfo() to show the battery capacity.

*/

using System;

namespace MultilevelInheritanceDemo
{
    // Base class
    class Vehicle
    {
        public string Make { get; set; }
        public string Model { get; set; }

        public Vehicle(string make, string model)
        {
            Make = make;
            Model = model;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Vehicle Make: {Make}, Model: {Model}");
        }
    }

    // Derived class from Vehicle
    class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string make, string model, int numberOfDoors)
            : base(make, model)
        {
            NumberOfDoors = numberOfDoors;
        }

        public void DisplayCarInfo()
        {
            Console.WriteLine($"Car with {NumberOfDoors} doors.");
        }
    }

    // Derived class from Car
    class ElectricCar : Car
    {
        public int BatteryCapacity { get; set; } // in kWh

        public ElectricCar(string make, string model, int numberOfDoors, int batteryCapacity)
            : base(make, model, numberOfDoors)
        {
            BatteryCapacity = batteryCapacity;
        }

        public void DisplayElectricCarInfo()
        {
            Console.WriteLine($"Electric Car with Battery Capacity: {BatteryCapacity} kWh.");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Vehicle Management System ===\n");

    //         ElectricCar myTesla = new ElectricCar("Tesla", "Model S", 4, 100);

    //         myTesla.DisplayInfo();
    //         myTesla.DisplayCarInfo();
    //         myTesla.DisplayElectricCarInfo();

    //         Console.WriteLine("\nMultilevel inheritance demonstrated successfully.");
    //     }
    // }
}
