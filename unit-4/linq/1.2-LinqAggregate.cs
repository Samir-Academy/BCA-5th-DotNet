using System;
using System.Collections.Generic;
using System.Linq;

class LinqAggregate {
    
    class Student {
        public int sid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        
        public Student(int sid, string name, string address) {
            this.sid = sid;
            this.name = name;
            this.address = address;
        }
    }

    public static void invok1() {
        List<int> addresses = new List<int>() {10, 20, 30, 40};
        int max = addresses.Max();
        int min = addresses.Min();
        double avg = addresses.Average();
        int sum = addresses.Sum();
        int count = addresses.Count();

        Console.WriteLine($"Max: {max}");
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Avg: {avg}");
        Console.WriteLine($"Sum: {sum}");   
        Console.WriteLine($"Count: {count}");
    }

    public static void invoke2() {
        List<Student> students = new List<Student>() {
            new Student(1, "John", "New York"),
            new Student(2, "Jane", "Los Angeles"),
            new Student(3, "Sam", "Chicago"),
            new Student(4, "Sara", "Houston")
        };
        var studentCount = students.Count();
        var studentMax = students.Max(s => s.sid);
        Console.WriteLine($"Student Count: {studentCount}");
        Console.WriteLine($"Student Max ID: {studentMax}");
    }
}
