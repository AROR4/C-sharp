using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public int Grade { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Raghav", Age = 21, Grade = 85 },
            new Student { Name = "Aman", Age = 22, Grade = 72 },
            new Student { Name = "Priya", Age = 20, Grade = 90 },
            new Student { Name = "Neha", Age = 21, Grade = 60 },
            new Student { Name = "Karan", Age = 23, Grade = 88 }
        };

        Console.Write("Enter minimum grade to filter: ");
        if (!int.TryParse(Console.ReadLine(), out int minGrade))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        Console.WriteLine("\nChoose sorting option:");
        Console.WriteLine("1. Sort by Name");
        Console.WriteLine("2. Sort by Grade");
        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        IEnumerable<Student> result;

        if (choice == "1")
        {
            result = students
                .Where(s => s.Grade >= minGrade)
                .OrderBy(s => s.Name);
        }
        else if (choice == "2")
        {
            result = students
                .Where(s => s.Grade >= minGrade)
                .OrderByDescending(s => s.Grade);
        }
        else
        {
            Console.WriteLine("Invalid choice!");
            return;
        }

        Console.WriteLine("\n--- Filtered Students ---");

        foreach (var s in result)
        {
            Console.WriteLine($"{s.Name} | Age: {s.Age} | Grade: {s.Grade}");
        }
    }
}