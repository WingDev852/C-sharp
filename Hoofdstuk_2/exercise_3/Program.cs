namespace exercise_3;

class Program
{
    static void Main(string[] args)
    {
        int september = 224;
        int oktober = 177;
        int november = 210;

        double gemiddeld = (september + oktober + november)/3.0;
        Console.WriteLine($"Je sliep gemiddeld: {gemiddeld} uren per maand.");
    }
}
