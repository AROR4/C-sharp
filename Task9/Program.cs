using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Method)]
public class RunnableAttribute : Attribute
{
}

public class Tasks
{
    [Runnable]
    public void Task1()
    {
        Console.WriteLine("Task 1 executed!");
    }

    [Runnable]
    public void Task2()
    {
        Console.WriteLine("Task 2 executed!");
    }

    public void NotRunnable()
    {
        Console.WriteLine("You should NOT see this!");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Scanning for runnable methods...\n");

        var assembly = Assembly.GetExecutingAssembly();

        foreach (var type in assembly.GetTypes())
        {
            foreach (var method in type.GetMethods())
            {
                if (method.GetCustomAttribute(typeof(RunnableAttribute)) != null)
                {
                    object instance = Activator.CreateInstance(type);

                    method.Invoke(instance, null);
                }
            }
        }
    }
}