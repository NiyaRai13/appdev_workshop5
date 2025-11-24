// Program.cs  
class Program
{
    static void Main()
    {
        Printer printer = new Printer();

        // Calling overloaded methods
        printer.Print("Hello World!");
        printer.Print(42);
        printer.Print("C# Programming", 3);
    }
}