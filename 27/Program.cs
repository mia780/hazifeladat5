using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Írj be egy számot: ");
            int szam=int.Parse(Console.ReadLine());

            for (int i = 0; i <= szam; i++) 
            {
                int oszto = 0;
                for(int j = 1; j <= i; j++) //megnézem mivel osztható
                {
                    if (i % j == 0)//megszámoljuk az osztókat
                        oszto++;
                }
                if (oszto == 2) // ha 2 osztója van akkor prímszám
                {
                    Console.WriteLine(i);
                }
               

            }
            Console.ReadKey();
            
        }
    }
}
