
int koninginnenhapje = 10;
int drank = 2;

System.Console.WriteLine("Frietjes?");
int bestelling1 = int.Parse(Console.ReadLine());
int prijs_frietjes = 20 * bestelling1;
System.Console.WriteLine($"Tussenprijs= {prijs_frietjes} euro");

System.Console.WriteLine("Koninginnenhapje??");
int bestelling2 = int.Parse(Console.ReadLine());
int prijs_Koninginnenhapje = 10 * bestelling2;
System.Console.WriteLine($"Tussenprijs= {prijs_frietjes} euro + {prijs_Koninginnenhapje} euro");

System.Console.WriteLine("Ijsje??");
int bestelling3 = int.Parse(Console.ReadLine());
int prijs_ijsje= 3 * bestelling3;
System.Console.WriteLine($"Tussenprijs= {prijs_frietjes} euro + {prijs_Koninginnenhapje} euro + {prijs_ijsje} euro");

System.Console.WriteLine("Dranken??");
int bestelling4 = int.Parse(Console.ReadLine());
int prijs_drank= 2 * bestelling4;
System.Console.WriteLine($"Tussenprijs= {prijs_frietjes} euro + {prijs_Koninginnenhapje} euro + {prijs_ijsje} euro + {prijs_drank} euro");

System.Console.WriteLine($"Het totaal te betalen bedrag is {prijs_frietjes + prijs_Koninginnenhapje + prijs_ijsje + prijs_drank} euro");