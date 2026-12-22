namespace exercise_0;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        double ticketprijs = 249.99;
        double luchthaventaks = 37.5;
        int vluchtnummer = 42;
        string gebruiker = Environment.UserName;
        string pcnaam = Environment.MachineName;

        Console.WriteLine("Boardingpass generator");
        Console.WriteLine("**********************");
        Console.WriteLine("Naam passagier: ");
        string naam = Console.ReadLine();
        Console.WriteLine("Vertrekplaats: ");
        string vertrekplaats = Console.ReadLine();
        Console.WriteLine("Bestemming:");
        string bestemming = Console.ReadLine();
        Console.WriteLine("Gate:");
        string gate = Console.ReadLine();


         Console.Clear();
          Console.WriteLine("Ticket wordt geregeneert...Druk enter");
         Console.ReadLine();
        
         Console.WriteLine("****************************************");
         Console.WriteLine($"\u2708 BOARDINGPASS SN{vluchtnummer:D4}");
        Console.WriteLine("****************************************");
        Console.WriteLine($"Passagier: {naam} ({naam.Length} tekens)");
        Console.WriteLine($"Van: {vertrekplaats}");
        Console.WriteLine($"Naar: {bestemming}");
        Console.WriteLine($"Gate: {gate}");
        Console.WriteLine($"Ticket: €{ticketprijs}");
        Console.WriteLine($"Taksen: €{luchthaventaks:F2}");
        Console.WriteLine($"Totaal: €{ticketprijs + luchthaventaks} \n");
        Console.WriteLine($"afdrukt door {gebruiker} {pcnaam}");
        Console.WriteLine($@"Pass bewaard als C:\Boardingpasses\{gate}\{naam}.txt");
        Console.WriteLine("****************************************");
        Console.WriteLine($"Beste {naam}, wees ten laatste 30 minuten voor vertrek aan gate {gate}. " +
                  "Onze crew zegt het graag zo: \"Deuren dicht is deuren dicht.\" " +
                  $"Goede reis naar {bestemming}!");



    }


}
