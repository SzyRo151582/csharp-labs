using System;

namespace Cone
{
    class Program
    {
        static void Main(string[] args)
        {
            // The total surface area and volume of a cone
            double r, h, l, V, P;

            Console.Write("Enter r=");
            r = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter h=");
            h = Convert.ToDouble(Console.ReadLine());

            l = Math.Sqrt(r * r + h * h);
            V = 1.0 / 3 * Math.PI * r * r * h;
            P = Math.PI * r * (r + l);

            Console.WriteLine("V={0}", V);
            Console.WriteLine("P={0}", P);

        }
    }
}

