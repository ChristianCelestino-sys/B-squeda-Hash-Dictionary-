using System;
using System.Collections.Generic;

class HashSearchDemo
{
    static void Main()
    {
        Dictionary<int, string> data = new Dictionary<int, string>()
        {
            {1, "Apple"},
            {2, "Banana"},
            {3, "Orange"},
            {4, "Man"}
        };

        int key = 4;

        if (data.ContainsKey(key))
            Console.WriteLine("Element found: " + data[key]);
        else
            Console.WriteLine("Element not found");

        Console.ReadKey();
    }
}
