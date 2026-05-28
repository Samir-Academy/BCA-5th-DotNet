// using System;

// // Declare the delegate
// public delegate void MathOperation(int x, int y);

// class Calculator
// {
//     public static void Add(int a, int b)
//     {
//         Console.WriteLine($"Addition: {a + b}");
//     }

//     public static void Subtract(int a, int b)
//     {
//         Console.WriteLine($"Subtraction: {a - b}");
//     }

//     public static void Multiply(int a, int b)
//     {
//         Console.WriteLine($"Multiplication: {a * b}");
//     }

//     static void Main()
//     {
//         // Create delegate instances
//         MathOperation operation1 = Add;
//         MathOperation operation2 = Subtract;
//         MathOperation operation3 = Multiply;

//         // Using delegates
//         operation1(10, 5);  // Calls Add method
//         operation2(10, 5);  // Calls Subtract method
//         operation3(10, 5);  // Calls Multiply method

//         // Multicast delegate
//         MathOperation allOperations = Add;
//         allOperations += Subtract;
//         allOperations += Multiply;

//         Console.WriteLine("\nPerforming all operations:");
//         allOperations(20, 10);  // Calls all three methods in sequence
//     }
// }