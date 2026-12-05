System.Console.WriteLine("Voer je bedrag in: ");
int bedrag_1 = int.Parse(Console.ReadLine());
System.Console.WriteLine($"De poef staat op {bedrag_1} euro");

System.Console.WriteLine("Voer je bedrag in: ");
int bedrag_2 = int.Parse(Console.ReadLine());
System.Console.WriteLine($"De poef staat op {bedrag_2 + bedrag_1} euro");

System.Console.WriteLine("Voer je bedrag in: ");
int bedrag_3 = int.Parse(Console.ReadLine());
System.Console.WriteLine($"De poef staat op {bedrag_3 + bedrag_1 + bedrag_2} euro");

System.Console.WriteLine("Voer je bedrag in: ");
int bedrag_4 = int.Parse(Console.ReadLine());
System.Console.WriteLine($"De poef staat op {bedrag_4 + bedrag_3 + bedrag_2 + bedrag_1} euro");

System.Console.WriteLine("Voer je bedrag in: ");
int bedrag_5 = int.Parse(Console.ReadLine());
System.Console.WriteLine($"De poef staat op {bedrag_5 + bedrag_4 + bedrag_3 + bedrag_2 +bedrag_1} euro");

int totaal_bedrag = bedrag_1 + bedrag_2 + bedrag_3 + bedrag_4 + bedrag_5;

System.Console.WriteLine("*************************");

System.Console.WriteLine($"Het totaal van de poef is {totaal_bedrag} euro en zal 4 weken duren om volledig afbetaald te worden.");



