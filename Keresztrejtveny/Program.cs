namespace Keresztrejtveny
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            KeresztrejtvenyRacs r1 = new KeresztrejtvenyRacs("kr1.txt");
            Console.WriteLine("5. feladat: Labiritntus adatai");
            Console.WriteLine($"\tSorok száma: {r1.SorokDb}");
            Console.WriteLine($"\tOszlopok száma: {r1.OszlopokDb}");
            Console.WriteLine("6. feladat:");
            r1.KiirRacs();
        }
    }
}
