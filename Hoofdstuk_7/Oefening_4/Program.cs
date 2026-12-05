

string keuze = "+";

while (keuze != "q")
{
    Console.WriteLine("\n--- REKENMACHINE ---");
    Console.WriteLine("+ = Optellen");
    Console.WriteLine("- = Aftrekken");
    Console.WriteLine("* = Vermenigvuldigen");
    Console.WriteLine("/ = Delen");
    Console.WriteLine("q = Stoppen");



System.Console.WriteLine("geef eerste getal in");
int getal1 = int.Parse(Console.ReadLine());
System.Console.WriteLine("geef tweede getal in");
int getal2= int.Parse(Console.ReadLine());;

keuze = Console.ReadLine();

if(keuze == "+")
{
    System.Console.WriteLine("Resultaat: " + TelOp(getal1, getal2));
}
else if(keuze == "-")
    {
        System.Console.WriteLine("Resultaat: " + TrekAf(getal1, getal2));
    }
else if(keuze == "*")
    {
        System.Console.WriteLine("Resultaat: " + Vermenigvuldig(getal1, getal2));
    }
else if(keuze == "/")
    {
        System.Console.WriteLine("Resultaat: " + Deel(getal1, getal2));
    }

}



static double TelOp(double getal1, double getal2)
{
    return getal1 + getal2;
}

System.Console.WriteLine(TelOp(10,15));

static double TrekAf(double getal3, double getal4)
{
    return getal3 - getal4;
}

static double Vermenigvuldig (double getal5, double getal6)
{
    return getal5 * getal6;
}

static double Deel (double getal7, double getal8)
{
    return getal7 / getal8;
}



