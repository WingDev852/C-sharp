namespace exercise_10;

class Program
{
    static void Main(string[] args)
    {

    const double us_dollar = 1.08;
    const int STUKS_PER_STEMPEL = 4;
    double frieten = 4.50;
    double koninginnenhapje = 12.00;
    double cola = 2.50;

    int aantal_frieten = 2;
    int aantal_koninginnenhapje = 1;
    int aantal_cola = 3;

    double prijs_frieten = frieten * aantal_frieten;
    double prijs_koninginnenhapje = aantal_koninginnenhapje * koninginnenhapje;
    double prijs_cola = aantal_cola * cola;

    int totaalAantal = aantal_frieten + aantal_koninginnenhapje + aantal_cola;

    double totaalbedrag = prijs_frieten + prijs_cola + prijs_koninginnenhapje;

    double gemiddeld = totaalbedrag/ (aantal_frieten + aantal_koninginnenhapje + aantal_cola);

    Console.WriteLine("Kassa wordt geladen... druk op enter");
    Console.ReadLine();
    Console.Clear();
    Console.WriteLine("*************************");
    Console.WriteLine("KASSATICKET");
    Console.WriteLine("*************************");
    Console.Write($"2 x Friet: ");
    Console.WriteLine(prijs_frieten + " euro");
    Console.Write($"1 x Koninginha: ");
    Console.WriteLine(prijs_koninginnenhapje + " euro");
    Console.Write($"3 x Cola: ");
    Console.WriteLine(prijs_cola+ " euro");
    Console.WriteLine("-------------------------");
    Console.ForegroundColor = ConsoleColor.Red;
    System.Console.Write("Totaal (EU): ");
    Console.WriteLine(totaalbedrag + " euro");
     Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Totaal (USD): ");
    Console.WriteLine(totaalbedrag * us_dollar + " dollar");
    Console.ResetColor();
    Console.WriteLine("-------------------------");
    Console.Write("Gemiddeld/Prod: ");
    Console.WriteLine(gemiddeld + " euro");
    Console.Write("Stempels: ");
    Console.WriteLine(STUKS_PER_STEMPEL % 3);
    Console.Write("Stuks over: ");
    Console.WriteLine(totaalAantal % STUKS_PER_STEMPEL);
    }
}
