// See https://aka.ms/new-console-template for more information
//Start:
//while (true) { 
class Program
{
    void Main(int a=1)
    {
        Console.WriteLine($"Oszlopok: {Console.WindowWidth}");
        Console.WriteLine($"Sorok: {Console.WindowHeight}");
        int hossz = "Hello, World!".Length;
        int kozepV = Console.WindowWidth / 2 - hossz / 2;
        int kozepF = Console.WindowHeight / 2;
        Console.SetCursorPosition(kozepV, kozepF);
        Console.Write("Hello, World!");
        ConsoleKeyInfo cki = Console.ReadKey(true);
        if (cki.Key == ConsoleKey.Escape)
        {
            Environment.Exit(0);
        }
        else
        {
            Console.Clear();
            Program.Main();
            //goto Start;
        }
    }
    static void Main()
    {
        Console.WriteLine($"Oszlopok: {Console.WindowWidth}");
        Console.WriteLine($"Sorok: {Console.WindowHeight}");
        int hossz = "Hello, World!".Length;
        int kozepV = Console.WindowWidth / 2 - hossz / 2;
        int kozepF = Console.WindowHeight / 2;
        Console.SetCursorPosition(kozepV, kozepF);
        Console.Write("Hello, World!");
        ConsoleKeyInfo cki = Console.ReadKey(true);
        if (cki.Key == ConsoleKey.Escape)
        {
            Environment.Exit(0);
        }
        else
        {
            Console.Clear();
            //(new Program()).Main(1);
            (new Program()).Main();
            //goto Start;
        }
    }
}
//}
