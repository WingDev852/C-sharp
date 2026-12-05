using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
static int GrootsteVanDrie(int getal1, int getal2, int getal3)
{
       int grootste = getal1;

    if (getal2 > grootste)
    {
        grootste = getal2;
    }

    if (getal3 > grootste)
    {
        grootste = getal3;
    }

    return grootste;
}

System.Console.WriteLine(GrootsteVanDrie(10,9,8));