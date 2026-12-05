namespace Oef_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geef getal 1: ");
            double getal1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Geef getal 2: ");
            double getal2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Geef getal 3: ");
            double getal3 = double.Parse(Console.ReadLine());

            double average = (getal1 + getal2 + getal3) / 3;

            Console.WriteLine($"Het gemiddelde hiervan is: {average}");

        }
    }
}
