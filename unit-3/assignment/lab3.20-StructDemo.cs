/*
WAP in C# to demonstrate the use of structs.
Consider a Point of Sale (POS) system that tracks the position of items on a touchscreen layout.
Define a struct named Position with two fields: X and Y (coordinates).
Create a method Display() to print the position.
In the Main() method, create instances of the Position struct and call the method to display the data.
*/
using System;

namespace StructDemo
{
    struct Position
    {
        public int X;
        public int Y;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Display()
        {
            Console.WriteLine($"Item Position -> X: {X}, Y: {Y}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Position item1 = new Position(5, 10);
    //         Position item2 = new Position(15, 20);

    //         item1.Display();
    //         item2.Display();
    //     }
    // }
}
