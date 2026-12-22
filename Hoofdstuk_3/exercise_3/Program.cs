namespace exercise_3;

class Program
{
    static void Main(string[] args)
    {
        string personage1 = "Alice";
        string personage2 = "Bob";

        string dialoog = $"{personage1} \"Hoe gaat het met je?\"\n\t{personage2} \"Goed, dank je! Hoe gaat het met jou\"\n{personage1}\"Ook goed, Bedankt dat je het vraagt\"";

        Console.WriteLine(dialoog);

        Console.WriteLine();
    }
}
