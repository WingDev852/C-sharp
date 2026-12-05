
namespace Oef_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geef de zijde: ");
            double vierkant = double.Parse(Console.ReadLine());

            double omtrek_vierkant = vierkant * 4;
            Console.WriteLine(omtrek_vierkant);

            Console.WriteLine($"Omtrek is {omtrek_vierkant}");

            double oppervlakte_vierkant = Math.Round(vierkant * vierkant, 2);

            

            Console.WriteLine($"Oppervlake is {oppervlakte_vierkant}");
            Console.WriteLine($"mooi getoond: {oppervlakte_vierkant:F2}");


            Console.ReadLine();

        }
    }
}
