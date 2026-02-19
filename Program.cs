using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multithreding
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Point p1 = new Point("A", 10, 20);

            Console.WriteLine("Correct argument:");
            PrintPoint(p1);

            Console.WriteLine("\nIncorrect argument:");
            PrintPoint(123);

            Console.ReadLine();
        }

        static void PrintPoint(object obj)
        {
            if (obj is Point p)
            {
                Console.WriteLine(p);
            }
            else
            {
                Console.WriteLine("Incorrect data! expecting class Point");
            }
        }
    }
}
