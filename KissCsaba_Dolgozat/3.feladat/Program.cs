using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg az életkorodat: ");
            int kor = int.Parse(Console.ReadLine());
            if (kor >= 18)
            {
                Console.WriteLine("Te nagykorú vagy.");
            }
            else if(kor < 18 && kor > 0)
            {
                Console.WriteLine("Te még kiskorú vagy.");
            }
            else
            {
                Console.WriteLine("Hibás adat.");
            }

            Console.ReadKey();
        }
    }
}
