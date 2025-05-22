/*
WAP in C# to demonstrate the use of stack by using contains(), clear(), peek(), push()  and pop() methods.
Consider a Browser History System where the user navigates through web pages:
Use a Stack<string> to represent the browsing history (last visited page URL is on top e.g ‘www.google.com’).
Use Push() to add a new page URL to the history stack.
Use Pop() to go back to the previous page by removing the current top page URL.
Use Peek() to view the current page URL without removing it.
Use Contains() to check if a particular page URL is in the browsing history.
Use Clear() to clear the entire browsing history.
*/

using System;
using System.Collections.Generic;

namespace StackDemo
{
    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create a stack to hold browser history pages
    //         Stack<string> browserHistory = new Stack<string>();

    //         // Push pages to the history
    //         browserHistory.Push("www.google.com");
    //         browserHistory.Push("www.github.com");
    //         browserHistory.Push("www.stackoverflow.com");

    //         // Peek to see the current page
    //         Console.WriteLine($"Current page: {browserHistory.Peek()}");

    //         // Check if a page exists in the history
    //         Console.WriteLine($"Is 'www.github.com' in history? {browserHistory.Contains("www.github.com")}");

    //         // Pop to go back to the previous page
    //         Console.WriteLine($"Going back from: {browserHistory.Pop()}");

    //         // Peek again after popping
    //         Console.WriteLine($"Current page after going back: {browserHistory.Peek()}");

    //         // Clear the browsing history
    //         browserHistory.Clear();
    //         Console.WriteLine($"Browsing history cleared. Total pages now: {browserHistory.Count}");
    //     }
    // }
}
