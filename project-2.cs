using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        Dictionary<int, string> dict = new Dictionary<int, string>();

        while (running)
        {
            Console.WriteLine("\nDictionary Menu");
            Console.WriteLine("1. Populate Dictionary");
            Console.WriteLine("2. Display Dictionary");
            Console.WriteLine("3. Remove a Key");
            Console.WriteLine("4. Add New Key and Value");
            Console.WriteLine("5. Add Value to Existing Key");
            Console.WriteLine("6. Sort Keys");
            Console.WriteLine("7. Exit");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Populate Dictionary");
                    populate(dict);
                    break;

                case "2":
                    Console.WriteLine("Display Dictionary");
                    display(dict);
                    break;

                case "3":
                    Console.WriteLine("Remove a Key");
                    remove(dict);
                    break;

                case "4":
                    Console.WriteLine("Add New Key and Value");
                    add(dict); 
                    break;

                case "5":
                    Console.WriteLine("Add Value to Existing Key");
                    addExisting(dict);
                    break;

                case "6":
                    Console.WriteLine("Sort Keys");
                    dict = dict.OrderBy(kvp => kvp.Key).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                    Console.WriteLine("Dictionary sorted by keys.");
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

    }

    static void populate(Dictionary<int, string> dict)
    {
        for(int i = 0; i < 10; i++)
        {
            string value = "HELLO WORLD!";
            dict[i] = value;
        }
        Console.WriteLine("Dictionary populated with 10 items.");
    }

    static void display(Dictionary<int, string> dict)
    {
        foreach(KeyValuePair<int, string> element in dict)
        {
            Console.WriteLine("Key: {0} and Value: {1}", element.Key, element.Value);
        }
    } 

    static void remove(Dictionary<int, string> dict)
    {
        Console.Write("Enter Key to Remove: ");
        if (int.TryParse(Console.ReadLine(), out int removeKey))
        {
            if (dict.Remove(removeKey))
                Console.WriteLine($"Key {removeKey} removed successfully.");
            else
                Console.WriteLine($"Key {removeKey} not found.");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }
    }

    static void add(Dictionary<int, string> dict)
    {
        Console.Write("Enter a number: ");
        if (int.TryParse(Console.ReadLine(), out int newKey))
        {
            Console.Write("Enter a string: ");
            string value = Console.ReadLine();
            
            if (dict.ContainsKey(newKey))
                Console.WriteLine($"Key {newKey} already exists. Use option 5 to update its value.");
            else
                dict[newKey] = value;
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }
    }

    static void addExisting(Dictionary<int, string> dict)
    {
        Console.Write("Which key? (");
        foreach(int existingKey in dict.Keys)
        {
            Console.Write("{0} ", existingKey);
        }
        Console.Write("): ");
        
        if (int.TryParse(Console.ReadLine(), out int selectedKey))
        {
            if (dict.ContainsKey(selectedKey))
            {
                Console.Write("Enter new Value: ");
                string value = Console.ReadLine();
                dict[selectedKey] = value;
                Console.WriteLine($"Key {selectedKey} updated successfully.");
            }
            else
            {
                Console.WriteLine($"Key {selectedKey} not found in dictionary.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }
    }
}