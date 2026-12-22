namespace exercise_1;

class Program
{
    static void Main(string[] args)
    {
    Console.WriteLine("Geef je naam:");
    string name = Console.ReadLine();
    Console.WriteLine("Geef een zelfstandingnaamwoord:");
    string zelfstandingnaamwoord = Console.ReadLine();
    Console.WriteLine("Geef een adjectief:");
    string adjectief = Console.ReadLine();
    Console.WriteLine("Geef een werkwoord:");
    string werkwoord = Console.ReadLine();
    Console.WriteLine("Geef een uitroep:");
    string uitroep = Console.ReadLine();

    Console.WriteLine("\nHier komt het\n");

    Console.WriteLine($"Op een dag ging {name} naar de AP Hogeschool. Hij zag daar een {adjectief} {zelfstandingnaamwoord}" +
     $"en vond dat zo grappig dat hij begon te {werkwoord}.Toen de docent vroeg wat er zo " + 
    $"grappig was, riep {name} \"{uitroep}!\" De naam {name} telt {name.Length} letters.");
    }
}
