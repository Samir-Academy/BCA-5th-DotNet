/*
WAP in C# to demonstrate the use of generics.
Consider a Data Storage System where you want to create a generic container that can store any type of data — like integers, strings, or custom objects — and retrieve them safely without casting.
Define a generic class Storage<T> with a private field to hold a value of type T.
Include methods SetItem(T item) to set the value and GetItem() to retrieve it.
In the Main() method, create objects of Storage for different data types (int, string) and display the stored values using the generic methods.
*/
using System;

namespace GenericsDemo
{
    // Generic class Storage<T>
    class Storage<T>
    {
        private T item;

        public void SetItem(T item)
        {
            this.item = item;
        }

        public T GetItem()
        {
            return item;
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Storage for int
    //         Storage<int> intStorage = new Storage<int>();
    //         intStorage.SetItem(100);
    //         Console.WriteLine($"Stored integer: {intStorage.GetItem()}");

    //         // Storage for string
    //         Storage<string> stringStorage = new Storage<string>();
    //         stringStorage.SetItem("Hello Generics");
    //         Console.WriteLine($"Stored string: {stringStorage.GetItem()}");

    //         // Storage for custom type
    //         Storage<DateTime> dateStorage = new Storage<DateTime>();
    //         dateStorage.SetItem(DateTime.Now);
    //         Console.WriteLine($"Stored date: {dateStorage.GetItem()}");
    //     }
    // }
}
