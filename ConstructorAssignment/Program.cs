using System; // Provides Console.WriteLine for displaying the student's details.

namespace ConstructorAssignment // Groups the classes used in this assignment.
{
    // Contains the program entry point and demonstrates constructor chaining.
    internal class Program
    {
        // Main is the first method that runs when the console application starts.
        private static void Main()
        {
            // Use var to let the compiler infer that student has the Student type.
            var student = new Student("Maya");

            // Display the values assigned by the chained Student constructors.
            Console.WriteLine($"Student: {student.Name}");
            Console.WriteLine($"Age: {student.Age}");
        }
    }

    // Represents a student and defines constructors for assigning student details.
    internal class Student
    {
        // Store the constant default age used by the one-argument constructor.
        private const int DefaultAge = 18;

        // Store the student's name assigned by the constructor.
        public string Name { get; }

        // Store the student's age assigned by the constructor.
        public int Age { get; }

        // Create a student with a name and chain to the constructor that accepts both values.
        public Student(string name) : this(name, DefaultAge)
        {
            // The constructor body is empty because the chained constructor performs initialization.
        }

        // Create a student with both a name and an age.
        public Student(string name, int age)
        {
            // Assign the supplied name to the student's Name property.
            Name = name;

            // Assign the supplied age to the student's Age property.
            Age = age;
        }
    }
}
