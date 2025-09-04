using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Írj be egy számot: ");
            int szam = int.Parse(Console.ReadLine());
            List<int> primszamok = Primszamok(szam); // egy listába belerakom az összes prímet a számig
            int osztohely = 0;

            while (szam != 1) // ha a szám 1 állj
            {
                if (szam % primszamok[osztohely] == 0) // elosztom azzal ahol tartok
                {
                    szam /= primszamok[osztohely];
                    Console.WriteLine(primszamok[osztohely]);
                }
                else
                {
                    osztohely++; // ha nem osztható ugrás a következő prímszámra
                }
            }
            Console.ReadKey();
        }

        static List<int> Primszamok(int szam)
        {
            List<int> primek = new List<int>();
            for (int i = 0; i <= szam; i++)
            {
                int oszto = 0;
                for (int j = 1; j <= i; j++) //megnézem mivel osztható
                {
                    if (i % j == 0)//megszámoljuk az osztókat
                        oszto++;
                }
                if (oszto == 2) // ha 2 osztója van akkor prímszám
                {
                    primek.Add(i);
                }
            }
            return primek;
        }
    }
}
