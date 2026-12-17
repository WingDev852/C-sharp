namespace exercise_8;

class Program
{
    static void Main(string[] args)
    {
    double massa = 80.6;
    const double G_AARDE = 9.81;
    const double Mercurius = 0.38;
    const double Aarde = 1.00;
    const double Mars = 0.38;
    const double Jupiter = 2.34;
    const double Saturnus = 1.06;
    const double Uranus = 0.92;
    const double Naptunus = 1.19;
    const double Pluto = 0.06;



    Console.WriteLine($"je weegt op Mercurius {massa * G_AARDE * Mercurius} N");
    Console.WriteLine($"je weegt op Aarde {massa * G_AARDE * Aarde} N");
    Console.WriteLine($"je weegt op Mars {massa * G_AARDE * Mars} N");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"je weegt op Jupiter {massa * G_AARDE * Jupiter} N");
    Console.ResetColor();
    Console.WriteLine($"je weegt op Saturnus {massa * G_AARDE * Saturnus} N");
    Console.WriteLine($"je weegt op Uranus {massa * G_AARDE * Uranus} N");
    Console.WriteLine($"je weegt op Neptunus {massa * G_AARDE * Naptunus} N");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"je weegt op Pluto {massa * G_AARDE * Pluto} N");
   
  
    }
}
