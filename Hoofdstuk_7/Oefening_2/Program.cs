
static int Kwadraat(int getal)
{
    return getal*getal;
}

System.Console.WriteLine(Kwadraat(5));


static double BerekenStraal(double diameter)
{
    return diameter / 2;

}

System.Console.WriteLine(BerekenStraal(10));


static double BerekenOmtrek(double diameter)
{
    return Math.Round(3.14*diameter);
}

System.Console.WriteLine(BerekenOmtrek(20));


static double BerekenOppervlakte(double diameter)
{
    return Math.Round(3.14);
}

System.Console.WriteLine(BerekenOppervlakte(10));