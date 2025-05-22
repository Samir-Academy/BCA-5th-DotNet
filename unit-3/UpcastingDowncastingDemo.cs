// class UpcastingDowncastingDemo {
//     public static void Main(string[] args) {
//         // Upcasting
//         Animal animal = new Dog();
//         animal.Speak(); // Output: Woof!

//         // Downcasting
//         Dog dog = (Dog)animal;
//         dog.Bark(); // Output: Woof! Woof!
//     }   
// }

// class Animal {
//     public virtual void Speak() {
//         Console.WriteLine("Animal speaks");
//     }
// }

// class Dog : Animal {
//     public override void Speak() {
//         Console.WriteLine("Woof!");
//     }

//     public void Bark() {
//         Console.WriteLine("Woof! Woof!");
//     }
// }

// // This code demonstrates upcasting and downcasting in C#.
// // Upcasting is the process of converting a derived class reference to a base class reference.  
// // Downcasting is the process of converting a base class reference back to a derived class reference.
// // In this example, we create an instance of the Dog class and assign it to an Animal reference.
// // We then call the Speak method, which is overridden in the Dog class.
// // Finally, we downcast the Animal reference back to a Dog reference and call the Bark method.
// // This is a common pattern in object-oriented programming, allowing for polymorphism and code reuse.
// // Note: Downcasting should be done carefully, as it can lead to runtime exceptions if the object is not of the expected type.
// // In C#, you can use the 'as' operator for safe downcasting, which returns null if the cast fails.
// // Example of safe downcasting

// class SafeDowncastingDemo {
//     public static void Main(string[] args) {
//         Animal animal = new Dog();
//         Dog dog = animal as Dog;

//         if (dog != null) {
//             dog.Bark(); // Output: Woof! Woof!
//         } else {
//             Console.WriteLine("Downcasting failed.");
//         }
//     }
// }

// // This code demonstrates safe downcasting using the 'as' operator.
// // The 'as' operator attempts to cast the object and returns null if the cast fails.
// // This prevents runtime exceptions and allows for safer type checking.
// // In this example, we check if the downcast was successful by checking if the result is not null.
// // If the downcast is successful, we call the Bark method; otherwise, we print a message indicating failure.
// // This is a common practice in C# to ensure type safety and avoid exceptions during runtime.
// // Note: Always ensure that the object being downcasted is of the expected type to avoid runtime exceptions.
// // You can also use the 'is' operator to check the type before downcasting.
// // Example of using 'is' operator

// class IsOperatorDemo {
//     public static void Main(string[] args) {
//         Animal animal = new Dog();

//         if (animal is Dog dog) {
//             dog.Bark(); // Output: Woof! Woof!
//         } else {
//             Console.WriteLine("Downcasting failed.");
//         }
//     }
// }

// // This code demonstrates the use of the 'is' operator for type checking before downcasting.
// // The 'is' operator checks if the object is of a specific type and allows for safe downcasting.
// // In this example, we check if the animal is of type Dog before downcasting.
// // If the check is successful, we call the Bark method; otherwise, we print a message indicating failure.
// // This approach is safer and more readable than using explicit casting.
// // It also helps to avoid runtime exceptions and makes the code more maintainable.
// // In summary, upcasting and downcasting are important concepts in object-oriented programming.
// // They allow for polymorphism and code reuse, enabling developers to write flexible and extensible code.
// // By using safe downcasting techniques like the 'as' operator and the 'is' operator, we can ensure type safety and avoid runtime errors.
// // These techniques are widely used in C# and other object-oriented languages to manage type hierarchies and polymorphic behavior.
// // Understanding these concepts is crucial for writing robust and maintainable code in C#.
// // In conclusion, upcasting and downcasting are powerful tools in object-oriented programming.
// // They enable polymorphism and code reuse, allowing developers to create flexible and extensible applications.
// // By using safe downcasting techniques, we can ensure type safety and avoid runtime errors.
// // These concepts are essential for writing robust and maintainable code in C# and other object-oriented languages.
// // Understanding these concepts will help you become a better programmer and write more efficient code.
// // Happy coding!
