namespace exercise_4;

class Program
{
    static void Main(string[] args)
    {
     int getal = 5;
    getal++; //6
    getal += 3; // 9
    getal /= 2; //4
    Console.WriteLine(getal); //4

int a = 5;
int b = a++;
Console.WriteLine($"{a} {b}"); // 5 6 X 6 5

Console.WriteLine(9 / 2); //4
Console.WriteLine(9 / 2.0); //4.5
Console.WriteLine(1.0 * 7 / 2); //3.5
Console.WriteLine(1.0 * (7 / 2)); //3.0 X 3
Console.WriteLine(-7 / 2); //-3 
Console.WriteLine(17 % 5 * 2); //1 X 4

    }
}
