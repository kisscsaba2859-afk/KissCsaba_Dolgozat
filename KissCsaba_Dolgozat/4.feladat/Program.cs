using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generált számok: ");
            List<int> rSzamok = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < 21; i++)
            {
                int vSzam = rnd.Next(1, 101);
                rSzamok.Add(vSzam);
                Console.Write($"{vSzam} ");
            }
            


            Console.ReadKey();
        }
    }
}
