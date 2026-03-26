using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fractions
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creating an object (class instance)
            Frac u = new Frac(0.6);

            u.ShowFrac();
            if (u.ConvertFrac() == false)
            {
                Console.WriteLine("the denominator must be non-zero");
            }

            Console.WriteLine(u.NumericValue);

            Console.ReadLine();
        }
    }
}
