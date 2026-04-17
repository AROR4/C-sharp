using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFile = "input.txt";
        string outputFile = "output.txt";

        try
        {
            // Check if file exists
            if (!File.Exists(inputFile))
            {
                Console.WriteLine("Input file not found!");
                return;
            }

            // Read all text
            string text = File.ReadAllText(inputFile);

            // Process data
            int lineCount = File.ReadAllLines(inputFile).Length;
            int wordCount = text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

            string result = $"Lines: {lineCount}\nWords: {wordCount}";

            // Write to output file
            File.WriteAllText(outputFile, result);

            Console.WriteLine("Processing complete!");
            Console.WriteLine(result);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found exception occurred!");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"IO Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}