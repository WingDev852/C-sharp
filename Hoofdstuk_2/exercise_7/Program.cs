namespace exercise_7;

class Program
{
    static void Main(string[] args)
    {
        // const int DOOS_GROOTTE = 8;
        // int aantalEieren = 124;

        // int aantalDozen = 124/8;

        // int over = 124%8;

        // Console.WriteLine($"{aantalEieren} eieren passen in {aantalDozen} dozen van {DOOS_GROOTTE}. Je houdt {over} eieren over.");


        const int DOOS_GROOTTE = 8;
        int aantalEieren = 30;

        int aantalDozen = aantalEieren/DOOS_GROOTTE;

        int over = aantalEieren%DOOS_GROOTTE;

        Console.WriteLine($"{aantalEieren} eieren passen in {aantalDozen} dozen van {DOOS_GROOTTE}. Je houdt {over} eieren over.");

    }
}
