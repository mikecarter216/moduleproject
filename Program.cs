using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        string filePath = "checklist_output.txt";

        if (File.Exists(filePath))
        {
            Console.WriteLine("Previous saved checklist:");
            Console.WriteLine(File.ReadAllText(filePath));
        }

        var checklist = new List<(string Name, bool Completed)>
        {
            ("Variables", true),
            ("Expressions", false),
            ("Conditionals", false),
            ("Loops", true),
            ("Functions", false),
            ("Classes", false),
            ("Structures and Unions", false)
        };

        foreach (var item in checklist)
        {
            Console.WriteLine($"{item.Name} - {(item.Completed ? "Yes" : "No")}");
        }

        using (var sw = new StreamWriter(filePath))
        {
            foreach (var item in checklist)
            {
                sw.WriteLine($"{item.Name} - {(item.Completed ? "Yes" : "No")}");
            }
        }
    }
}
