using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Keresztrejtveny
{
    internal class KeresztrejtvenyRacs
    {
        private List<string> Adatsorok;
        private char[,] Racs;
        private int[,] Sorszamok;

        public int OszlopokDb => Adatsorok[0].Length;
        public int SorokDb => Adatsorok.Count;

        private void BeolvasAdatsorok(string forras)
        {
            foreach (var sor in File.ReadAllLines(forras))
            {
                this.Adatsorok.Add(sor);
            }
        }

        private void FeltoltRacs()
        {
            for (int sorIndex = 0; sorIndex < SorokDb; sorIndex++)
            {
                for (int oszlopIndex = 0; oszlopIndex < OszlopokDb; oszlopIndex++)
                {
                    Racs[sorIndex, oszlopIndex] = Adatsorok[sorIndex][oszlopIndex];
                }
            }
        }

        public void KiirRacs()
        {
            for (int sorIndex = 0; sorIndex < SorokDb; sorIndex++)
            {
                Console.Write("\t");
                for (int oszlopIndex = 0; oszlopIndex < OszlopokDb; oszlopIndex++)
                {
                    if (Racs[sorIndex, oszlopIndex] == '-')
                    {
                        Console.Write("[]");
                    }
                    else
                    {
                        Console.Write("##");
                    }
                    
                }
                Console.WriteLine();
            }
        }

        public int Leghosszabb()
        {
            int maxHossz = 0;

            for (int oszlopIndex = 0; oszlopIndex < OszlopokDb; oszlopIndex++)
            {
                int aktualisHossz = 0;

                for (int sorIndex = 0; sorIndex < SorokDb; sorIndex++)
                {
                    if (Racs[sorIndex, oszlopIndex] == '-')
                    {
                        aktualisHossz++;

                        if (aktualisHossz > maxHossz)
                        {
                            maxHossz = aktualisHossz;
                        }
                    }
                    else
                    {
                        aktualisHossz = 0;
                    }
                }
            }

            return maxHossz;
        }

        public KeresztrejtvenyRacs(string forras)
        {
            this.Adatsorok = new List<string>();
            BeolvasAdatsorok(forras);
            this.Racs = new char[SorokDb,OszlopokDb];
            FeltoltRacs();
        }
    }
}
