namespace exercise_12;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Geef de filmtitel: ");
        string film = Console.ReadLine();
        Console.Write("Geef de prijs: ");
        string prijs = Console.ReadLine();
        Console.Write("Geef je naam: ");
        string naam = Console.ReadLine();
        Console.WriteLine("------------------------------");
        Console.Write("Film: ");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(film);
        Console.ResetColor();
        Console.Write("Prijs: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{prijs} euro");
        Console.ResetColor();
        Console.Write("Naam: ");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(naam);
        Console.ResetColor();
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Veel kijk plezier met {film}, {naam}!");
    }
}
