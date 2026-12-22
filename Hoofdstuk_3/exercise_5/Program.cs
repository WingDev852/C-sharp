namespace exercise_5;

class Program
{
    static void Main(string[] args)
    {
int artikelnummer = 4217;
string omschrijving = "Jonge kaas";
double gewicht = 0.45;          // in kg
double prijsPerKilo = 27.44;

Console.WriteLine("******************************");
Console.WriteLine($"Artikel: {artikelnummer:D6}");
Console.WriteLine($"Omschrijving: {omschrijving}");
Console.WriteLine($"Gewicht: {gewicht:F3} kg");
Console.WriteLine($"Prijs per kg: €{prijsPerKilo} ");
Console.WriteLine($"Te betalen €{gewicht* prijsPerKilo:F2}");
Console.WriteLine("******************************");
    }
}
