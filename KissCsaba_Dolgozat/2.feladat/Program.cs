using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy számot: ");
            int szam1 = int.Parse(Console.ReadLine());
            Console.Write("Adj meg egy másik számot: ");
            int szam2 = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine($"{szam1}:{szam2}={szam1/szam2}, maradék {(double)szam1 % szam2}");

            Console.ReadKey();
        }
    }
}
