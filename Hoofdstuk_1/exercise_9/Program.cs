namespace exercise_9;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine("Wat is je vraag?");
         Console.ForegroundColor = ConsoleColor.Yellow;
        string antwoord = Console.ReadLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine("Wonen er Marsmannetjes op Mercurius? Dat is een interessante vraag! Ik zal er eens over");
        Console.ResetColor();
    }
}
