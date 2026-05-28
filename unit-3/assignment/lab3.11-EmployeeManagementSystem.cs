/*
Create a base class Employee with properties like Name, Id, and a method CalculateSalary(). Create derived classes:
FullTimeEmployee – Monthly salary
PartTimeEmployee – Hourly rate and hours worked
Intern – Fixed stipend
Override CalculateSalary() in each derived class to demonstrate polymorphism (overriding) by invoking CalculateSalary() on a list of Employee references i.e. List<Employee>
*/

using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem
{
    // Base class
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Virtual method for salary calculation
        public virtual double CalculateSalary()
        {
            return 0;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Salary: {CalculateSalary():C}");
        }
    }

    // Derived class for full-time employee
    public class FullTimeEmployee : Employee
    {
        public double MonthlySalary { get; set; }

        public FullTimeEmployee(int id, string name, double monthlySalary)
            : base(id, name)
        {
            MonthlySalary = monthlySalary;
        }

        public override double CalculateSalary()
        {
            return MonthlySalary;
        }
    }

    // Derived class for part-time employee
    public class PartTimeEmployee : Employee
    {
        public double HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public PartTimeEmployee(int id, string name, double hourlyRate, int hoursWorked)
            : base(id, name)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }

    // Derived class for intern
    public class Intern : Employee
    {
        public double Stipend { get; set; }

        public Intern(int id, string name, double stipend)
            : base(id, name)
        {
            Stipend = stipend;
        }

        public override double CalculateSalary()
        {
            return Stipend;
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create a list of employees (polymorphic)
    //         List<Employee> employees = new List<Employee>
    //         {
    //             new FullTimeEmployee(1, "Alice", 50000),
    //             new PartTimeEmployee(2, "Bob", 800, 20),
    //             new Intern(3, "Charlie", 10000)
    //         };

    //         Console.WriteLine("Employee Salary Details:\n");

    //         foreach (Employee emp in employees)
    //         {
    //             emp.DisplayInfo(); // Polymorphic behavior
    //         }
    //     }
    // }
}
