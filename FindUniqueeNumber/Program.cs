// See https://aka.ms/new-console-template for more information
using FindUniqueeNumber;
using System.Threading.Channels;

Fistunique fistunique = new Fistunique();
int[] myArray = { 1, 4, 6, 2, 1, 7, 4, 6, 2, 8 };

int unique = Fistunique.FirstUniqIterativ(myArray);
Console.WriteLine(unique);

Console.WriteLine("slut");
Console.WriteLine("-----------------------------------------------------------------");

Console.WriteLine("Kompleksitet N(o):");
TryAnArrow tryAnarrow = new TryAnArrow();
int[] myArray2 = { 1, 4, 6, 2, 1, 7, 4, 6, 2, 8 };
int unique2 = TryAnArrow.FirstUniqIterativ(myArray2);
Console.WriteLine(unique2);

Console.WriteLine("slut");