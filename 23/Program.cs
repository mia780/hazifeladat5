using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérek egy egész számot");
            int szam = int.Parse(Console.ReadLine());
            int holtart = 0;
            int eredetiszam = szam;
            while (szam % 2 == 0)// megnézem, hogy osztható 2-vel
            {
                szam /= 2; // ha oszthható elosztom
                holtart++;// számláló hány osztás volt

            }
            Console.Write($"{eredetiszam}=");
            for (int i = 0; i < holtart; i++)
            {
                Console.Write("2*");
            }

            Console.WriteLine($"{szam}");
            Console.ReadKey();



        }
    }
}
