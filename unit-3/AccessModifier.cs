using System;

namespace AccessModifiers
{
    // Base class with different access modifiers
    public class Person
    {
        // public: Accessible from anywhere
        public string Name = "John Doe";
        
        // private: Accessible only within this class
        private int age = 30;
        
        // protected: Accessible within this class and derived classes
        protected string nationality = "Nepalese";
        
        // internal: Accessible only within the same assembly
        internal string gender = "Male";
        
        // protected internal: Accessible within this assembly and by derived classes outside the assembly
        protected internal int id = 123;
        
        // private protected: Accessible only within the same assembly and by derived classes
        private protected string secret = "Family Secret";

        // Method to display private field 'age'
        public void ShowAge()
        {
            Console.WriteLine($"Age: {age}");  // Works because we're inside the same class
        }

        // Method to display protected field 'nationality'
        public void ShowNationality()
        {
            Console.WriteLine($"Nationality: {nationality}");  // Works because we're inside the same class
        }

        // Method to display internal field 'gender'
        public void ShowGender()
        {
            Console.WriteLine($"Gender: {gender}");  // Works because we're inside the same class
        }

        // Method to display protected internal field 'id'
        public void ShowId()
        {
            Console.WriteLine($"ID: {id}");  // Works because we're inside the same class
        }

        // Method to display private protected field 'secret'
        public void ShowSecret()
        {
            Console.WriteLine($"Secret: {secret}");  // Works because we're inside the same class
        }
    }

    // Derived class to test access to protected members
    public class Employee : Person
    {
        public void ShowEmployeeInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");          // public - accessible
            Console.WriteLine($"Nationality: {nationality}");    // protected - accessible in derived class
            Console.WriteLine($"ID: {id}");                       // protected internal - accessible in derived class
            // Console.WriteLine($"Secret: {secret}");          // ❌ private protected - not accessible in derived class
        }
    }

    // Another class in the same assembly
    public class AnotherClassInSameAssembly
    {
        public void ShowInfo()
        {
            Person p = new Person();
            Console.WriteLine(p.Name);          // public - accessible
            // Console.WriteLine(p.age);       // ❌ private - not accessible
            Console.WriteLine(p.gender);        // internal - accessible in same assembly
            Console.WriteLine(p.id);            // protected internal - accessible in same assembly
        }
    }

    // Class in a different assembly (this would not compile in a real scenario)
    public class DerivedOutsideAssembly : Person
    {
        public void ShowInfo()
        {
            // Console.WriteLine(Name);      // ✅ public - accessible
            // Console.WriteLine(age);       // ❌ private - not accessible
            Console.WriteLine(nationality);  // ✅ protected - accessible in derived class
            // Console.WriteLine(gender);    // ❌ internal - not accessible outside assembly
            Console.WriteLine(id);           // ✅ protected internal - accessible in derived class
            // Console.WriteLine(secret);    // ❌ private protected - not accessible outside assembly
        }
    }

    // class Program
    // {
    //     static void Main()
    //     {
    //         Person person = new Person();
    //         person.ShowAge();
    //         person.ShowNationality();
    //         person.ShowGender();
    //         person.ShowId();
    //         person.ShowSecret();

    //         Employee employee = new Employee();
    //         employee.ShowEmployeeInfo();

    //         AnotherClassInSameAssembly anotherClass = new AnotherClassInSameAssembly();
    //         anotherClass.ShowInfo();
            
    //         // The following line won't compile in the same project, as it's referencing a class in a different assembly:
    //         // DerivedOutsideAssembly derived = new DerivedOutsideAssembly();
    //         // derived.ShowInfo();
    //     }
    // }
}

