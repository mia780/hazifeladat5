using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Írj be egy számot: ");
            int szam = int.Parse(Console.ReadLine());

            for (int i = 1; i <= szam; i++) // sorok
            {
                for (int j = 1; j <= szam; j++) // oszlopok
                {
                    Console.Write($"{i * j} "); // szorzatok kiírása
                }
                Console.WriteLine(); // sortörés a sorok végén
            }
            Console.ReadKey();
        }
    }
}
