/*
WAP in C# to demonstrate the use of queue by using enqueue(), dequeue() and peek() methods.
Consider a Customer Service System where customers are served in the order they arrive (FIFO).
Use a Queue<string> to represent customers waiting in line.
Demonstrate the enqueue process by adding customers to the queue using Enqueue().
Demonstrate the dequeue process by serving and removing the customer at the front using Dequeue().
Demonstrate the peek process by checking who is next in line without removing them using Peek().
Create the queue, add customers, serve some customers, peek at the next customer, add more customers, and finally serve all remaining customers.
*/

using System;
using System.Collections.Generic;

namespace QueueDemo
{
    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create a queue to hold customer names
    //         Queue<string> customerQueue = new Queue<string>();

    //         // Enqueue customers
    //         customerQueue.Enqueue("Samir");
    //         customerQueue.Enqueue("Aisha");
    //         customerQueue.Enqueue("Rohit");

    //         // Display the customer at the front without removing
    //         Console.WriteLine($"Next customer to be served: {customerQueue.Peek()}");

    //         // Serve customers using Dequeue
    //         Console.WriteLine($"Serving customer: {customerQueue.Dequeue()}");
    //         Console.WriteLine($"Serving customer: {customerQueue.Dequeue()}");

    //         // Display the next customer after serving
    //         Console.WriteLine($"Next customer to be served: {customerQueue.Peek()}");

    //         // Enqueue another customer
    //         customerQueue.Enqueue("Nisha");
    //         Console.WriteLine($"Added customer: Nisha");

    //         // Serve remaining customers
    //         while (customerQueue.Count > 0)
    //         {
    //             Console.WriteLine($"Serving customer: {customerQueue.Dequeue()}");
    //         }
    //     }
    // }
}
