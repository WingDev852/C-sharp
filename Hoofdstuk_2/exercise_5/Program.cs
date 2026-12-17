namespace exercise_5;

class Program
{
    static void Main(string[] args)
    {
        double prijs = 20;
        const double BTW = 1.21;

     double prijsMetBTW = prijs * BTW;

     Console.WriteLine(prijsMetBTW);

     Console.WriteLine($"Prijs is {prijs} euro zonder btw. Met BTW: {prijsMetBTW} euro");
       
    }
}
