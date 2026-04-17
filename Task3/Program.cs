using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> items = new List<string>();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Add Item");
            Console.WriteLine("2. Remove Item");
            Console.WriteLine("3. Display Items");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter item to add: ");
                    string addItem = Console.ReadLine().Trim();

                    if (!string.IsNullOrEmpty(addItem))
                    {
                        items.Add(addItem.ToUpper());
                        Console.WriteLine("Item added!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                    break;

                case "2":
                    Console.Write("Enter item to remove: ");
                    string removeItem = Console.ReadLine().Trim().ToUpper();

                    if (items.Remove(removeItem))
                    {
                        Console.WriteLine("Item removed!");
                    }
                    else
                    {
                        Console.WriteLine("Item not found!");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- ITEMS ---");
                    if (items.Count == 0)
                    {
                        Console.WriteLine("List is empty.");
                    }
                    else
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {items[i]}");
                        }
                    }
                    break;

                case "4":
                    running = false;
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}