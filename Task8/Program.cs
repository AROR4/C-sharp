using System;
using System.Collections.Generic;
using System.Linq;

public interface IRepository<T>
{
    void Add(T item);
    List<T> GetAll();
    T GetById(int id);
    void Update(int id, T item);
    void Delete(int id);
}

public class Repository<T> : IRepository<T> where T : class
{
    private Dictionary<int, T> storage = new Dictionary<int, T>();
    private int currentId = 1;

    public void Add(T item)
    {
        storage[currentId++] = item;
    }

    public List<T> GetAll()
    {
        return storage.Values.ToList();
    }

    public T GetById(int id)
    {
        return storage.ContainsKey(id) ? storage[id] : null;
    }

    public void Update(int id, T item)
    {
        if (storage.ContainsKey(id))
        {
            storage[id] = item;
        }
    }

    public void Delete(int id)
    {
        if (storage.ContainsKey(id))
        {
            storage.Remove(id);
        }
    }
}

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        IRepository<Student> repo = new Repository<Student>();

        // ADD
        repo.Add(new Student { Name = "Raghav", Age = 21 });
        repo.Add(new Student { Name = "Aman", Age = 22 });

        // GET ALL
        Console.WriteLine("All Students:");
        PrintAll(repo);

        var student = repo.GetById(1);
        Console.WriteLine($"\nStudent with ID 1: {student?.Name}");

        repo.Update(1, new Student { Name = "Raghav Updated", Age = 23 });

        repo.Delete(2);

        Console.WriteLine("\nAfter Update/Delete:");
        PrintAll(repo);
    }

    static void PrintAll(IRepository<Student> repo)
    {
        int id = 1;
        foreach (var s in repo.GetAll())
        {
            Console.WriteLine($"ID: {id++}, Name: {s.Name}, Age: {s.Age}");
        }
    }
}