using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            Console.WriteLine("Starting tasks...\n");

            var tasks = new List<Task<string>>
            {
                FetchData("API 1", 2000),
                FetchData("API 2", 3000),
                FetchData("API 3", 1000)
            };

            while (tasks.Count > 0)
            {
                // Get the first completed task
                Task<string> finishedTask = await Task.WhenAny(tasks);

                // Print result immediately
                Console.WriteLine(await finishedTask);

                // Remove completed task
                tasks.Remove(finishedTask);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task<string> FetchData(string source, int delay)
    {
        Console.WriteLine($"Fetching from {source}...");

        await Task.Delay(delay);

        return $"{source} finished after {delay}ms";
    }
}