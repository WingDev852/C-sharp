namespace exercise_4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(@"Bestand bewaard in C:\temp\notities.txt"); 
        Console.WriteLine("Bestand bewaard in C:\\temp\\notities.txt");
        // Verklaar wat er bij de eerste versie op het scherm verscheen.
        //omdat visual code ziet dat er \t een tab in plaats van een string hetzelfde bij \n
        // Verklaar waarom de tweede versie niet compileert, terwijl de eerste dat wel deed.
        //Want nu de computer ziet dat nog steeds als een \t maar \T bestaat niet met hoofdletter.
        // Herstel de lijn op twee manieren, zodat Bestand bewaard in C:\Temp\Notities.txt verschijnt.
        // Welke van Stevens twee versies is het gevaarlijkst?
    }
}
