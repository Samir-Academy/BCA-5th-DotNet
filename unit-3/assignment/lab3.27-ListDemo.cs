/*
WAP in C# to demonstrate the use of list by using add(), addRange(), remove(), removeAt(), sort(), insert(), count(), clear(), remoteAt() and search() methods.
Consider a Book Collection System where you maintain a list of book titles.
    Use a List<string> to store book titles.
    Use Add() to add single books.
    Use AddRange() to add multiple books at once.
    Use Remove() to remove a specific book by name.
    Use RemoveAt() to remove a book at a specific index.
    Use Insert() to insert a book at a particular position.
    Use Sort() to sort the book titles alphabetically.
    Use Count to find the number of books in the list.
    Use Clear() to remove all books.
    Demonstrate searching for a book by name using Contains() or IndexOf().
*/

using System;
using System.Collections.Generic;

namespace ListDemo
{
    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create a list of book titles
    //         List<string> books = new List<string>();

    //         // Add single books
    //         books.Add("The Alchemist");
    //         books.Add("1984");
    //         books.Add("To Kill a Mockingbird");

    //         // Add multiple books at once
    //         books.AddRange(new List<string> { "The Great Gatsby", "Moby Dick", "War and Peace" });

    //         Console.WriteLine("Books after adding:");
    //         DisplayBooks(books);

    //         // Remove a book by name
    //         books.Remove("Moby Dick");
    //         Console.WriteLine("\nBooks after removing 'Moby Dick':");
    //         DisplayBooks(books);

    //         // Remove a book at index 2
    //         books.RemoveAt(2);
    //         Console.WriteLine("\nBooks after removing book at index 2:");
    //         DisplayBooks(books);

    //         // Insert a book at index 1
    //         books.Insert(1, "Pride and Prejudice");
    //         Console.WriteLine("\nBooks after inserting 'Pride and Prejudice' at index 1:");
    //         DisplayBooks(books);

    //         // Sort the book titles alphabetically
    //         books.Sort();
    //         Console.WriteLine("\nBooks after sorting:");
    //         DisplayBooks(books);

    //         // Count the number of books
    //         Console.WriteLine($"\nTotal number of books: {books.Count}");

    //         // Search for a book
    //         string searchBook = "1984";
    //         if (books.Contains(searchBook))
    //         {
    //             Console.WriteLine($"'{searchBook}' found at index: {books.IndexOf(searchBook)}");
    //         }
    //         else
    //         {
    //             Console.WriteLine($"'{searchBook}' not found in the list.");
    //         }

    //         // Clear all books
    //         books.Clear();
    //         Console.WriteLine($"\nBooks cleared. Total books now: {books.Count}");
    //     }

    //     static void DisplayBooks(List<string> books)
    //     {
    //         foreach (var book in books)
    //         {
    //             Console.WriteLine(book);
    //         }
    //     }
    // }
}
