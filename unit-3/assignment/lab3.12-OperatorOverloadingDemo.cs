/*
WAP in C# to demonstrate operator overloading.
Consider a class Box that represents a 3D box in a warehouse.
The class Box contains fields Length, Width, and Height. It overloads the + operator to add the dimensions of two boxes and return a new box with combined dimensions. It also includes a method DisplayVolume() to calculate and display the volume of the box.
In the Main() method, create two Box objects, add them using the overloaded + operator, and display the volume of the resulting box.
*/

using System;

namespace OperatorOverloadingDemo
{
    class Box
    {
        // Fields
        public double Length;
        public double Width;
        public double Height;

        // Constructor
        public Box(double length, double width, double height)
        {
            Length = length;
            Width = width;
            Height = height;
        }

        // Overload + operator to add dimensions of two boxes
        public static Box operator +(Box b1, Box b2)
        {
            return new Box(
                b1.Length + b2.Length,
                b1.Width + b2.Width,
                b1.Height + b2.Height
            );
        }

        // Method to calculate and display volume
        public void DisplayVolume()
        {
            double volume = Length * Width * Height;
            Console.WriteLine($"Volume of the box: {volume} cubic units");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create two Box objects
    //         Box box1 = new Box(3.0, 4.0, 5.0);
    //         Box box2 = new Box(2.0, 3.0, 1.0);

    //         // Add the two boxes using overloaded + operator
    //         Box combinedBox = box1 + box2;

    //         // Display volume of the combined box
    //         combinedBox.DisplayVolume();
    //     }
    // }
}
