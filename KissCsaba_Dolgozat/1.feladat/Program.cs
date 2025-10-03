using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Egy kg alma ára: ");
            int ar = int.Parse(Console.ReadLine());
            Console.Write("Amennyi kg almát veszel: ");
            int kg = int.Parse(Console.ReadLine());
            Console.WriteLine($"Ennyi alma ára {kg*ar} korona.");

            Console.ReadKey();
        }
    }
}
