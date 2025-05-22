using System;

// 1. define a sayhelloworld() function
// 2. take a string argument and print it in the console
// 3. return thus generated string to the caller 
// 4. make another function print() to console log

class HelloWorld
{
    static void sayHello(float xay) {
        Console.WriteLine("Hello, ${namr}");
    }

    static string sayHello(int xay) {
        Console.WriteLine("Hello, ${namr}");
        return "xay";
    }

    static void sayHello(string name) {
        Console.WriteLine("Hello, "+ name);
    }

    static void sayHello() {
        Console.WriteLine("Hello");
    }
}

// 1. demonstrate a function overloading:
//     1.1. by argument overloading
//     1.2. by return type overloading
// 2. make a simple calculating functions return int
//     2.1. add()
//     2.2. subtract()
//     2.3. multiply()
//     2.4. divide()
