/*
WAP in C# to demonstrate the use of enum.
Consider a Task Management System where each task has a status. Use an enum to define different statuses like Pending, InProgress, Completed, and OnHold.
Define an enum called TaskStatus.
Create a class Task with fields: Title of type string and Status of type TaskStatus and method: DisplayStatus() which prints the task title and its status.
In the Main() method, create multiple Task objects with different statuses using status enum and invoke their DisplayStatus() method to show the output.
*/
using System;

namespace EnumDemo
{
    // Enum declaration
    enum TaskStatus
    {
        Pending,
        InProgress,
        Completed,
        OnHold
    }

    class Task
    {
        public string Title;
        public TaskStatus Status;

        public Task(string title, TaskStatus status)
        {
            Title = title;
            Status = status;
        }

        public void DisplayStatus()
        {
            Console.WriteLine($"Task: {Title} - Status: {Status}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Task task1 = new Task("Implement Login", TaskStatus.Pending);
    //         Task task2 = new Task("Design Database", TaskStatus.InProgress);
    //         Task task3 = new Task("Test API", TaskStatus.Completed);

    //         task1.DisplayStatus();
    //         task2.DisplayStatus();
    //         task3.DisplayStatus();
    //     }
    // }
}
