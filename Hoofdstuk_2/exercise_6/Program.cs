namespace exercise_6;

class Program
{
    static void Main(string[] args)
    {
       int celcius = 23;

       double fahrenheit = celcius * 9/5.0 + 32;

       Console.WriteLine($"{celcius} graden Celcius is {fahrenheit} graden Fahrenheit.");
    }
}
