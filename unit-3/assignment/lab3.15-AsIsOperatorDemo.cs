/*
WAP in C# to demonstrate the use of as and is operator.
Consider an Educational System where the base class is Person, with a field Name and a method ShowName(). Two derived classes are Student and Teacher, each with their own fields and methods:
Student has a field Grade and a method ShowStudentInfo().
Teacher has a field Subject and a method ShowTeacherInfo().
In the Main() method:
Use the is operator to check whether a Person reference refers to a Student or Teacher.
Use the as operator to safely cast the Person reference and access specific methods of Student or Teacher.

*/

using System;

namespace AsIsOperatorDemo
{
    // Base class
    class Person
    {
        public string Name;

        public Person(string name)
        {
            Name = name;
        }

        public void ShowName()
        {
            Console.WriteLine($"Name: {Name}");
        }
    }

    // Derived class: Student
    class Student : Person
    {
        public int Grade;

        public Student(string name, int grade) : base(name)
        {
            Grade = grade;
        }

        public void ShowStudentInfo()
        {
            Console.WriteLine($"Student: {Name}, Grade: {Grade}");
        }
    }

    // Derived class: Teacher
    class Teacher : Person
    {
        public string Subject;

        public Teacher(string name, string subject) : base(name)
        {
            Subject = subject;
        }

        public void ShowTeacherInfo()
        {
            Console.WriteLine($"Teacher: {Name}, Subject: {Subject}");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Demonstrating 'is' and 'as' Operators ===\n");

    //         Person[] people = new Person[3];
    //         people[0] = new Student("Alice", 10);
    //         people[1] = new Teacher("Mr. Brown", "Mathematics");
    //         people[2] = new Person("Generic Person");

    //         foreach (Person person in people)
    //         {
    //             Console.WriteLine($"Checking type of: {person.Name}");

    //             // Using 'is' operator
    //             if (person is Student)
    //             {
    //                 Console.WriteLine("This person is a Student.");
    //             }
    //             else if (person is Teacher)
    //             {
    //                 Console.WriteLine("This person is a Teacher.");
    //             }
    //             else
    //             {
    //                 Console.WriteLine("This person is a general Person.");
    //             }

    //             // Using 'as' operator
    //             Student student = person as Student;
    //             if (student != null)
    //             {
    //                 student.ShowStudentInfo();
    //             }

    //             Teacher teacher = person as Teacher;
    //             if (teacher != null)
    //             {
    //                 teacher.ShowTeacherInfo();
    //             }

    //             Console.WriteLine();
    //         }

    //         Console.WriteLine("Demonstration of 'is' and 'as' completed.");
    //     }
    // }
}
