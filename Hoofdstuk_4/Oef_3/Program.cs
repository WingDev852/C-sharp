using System.Runtime.Intrinsics.X86;

Console.WriteLine("Wat is uw Lengte in cm?");
double length = double.Parse(Console.ReadLine());

double length_meters = length /100;

Console.WriteLine("Wat is uw gewicht in kg?");
double gewicht = double.Parse(Console.ReadLine());

double bmi = Math.Round(gewicht / Math.Pow(length_meters, 2), 2);

System.Console.WriteLine($"Een persoon met een lengte van 1,8 m en een gewicht van 75 kg heeft een BMI van {bmi}");

