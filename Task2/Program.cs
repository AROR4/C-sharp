using System;

class Person
{
    // Properties
    public string Name { get; set; }
    public int Age { get; set; }

    // Method
    public void Introduce()
    {
        Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
    }
}

class Program
{
    static void Main()
    {
        // Creating objects
        Person p1 = new Person();
        p1.Name = "Raghav";
        p1.Age = 21;

        Person p2 = new Person();
        p2.Name = "Parag";
        p2.Age = 22;

        Person p3 = new Person();
        p3.Name = "Nipun";
        p3.Age = 20;

        // Calling method
        p1.Introduce();
        p2.Introduce();
        p3.Introduce();
    }
}