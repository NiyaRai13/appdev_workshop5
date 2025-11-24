using System;

public class Printer
{
    // Overloaded Print methods
    public void Print(string message)
    {
        Console.WriteLine($"Message: {message}");
    }

    public void Print(int number)
    {
        Console.WriteLine($"Number: {number}");
    }

    public void Print(string message, int count)
    {
        Console.WriteLine($"Printing '{message}' {count} times:");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}: {message}");
        }
    }
}

