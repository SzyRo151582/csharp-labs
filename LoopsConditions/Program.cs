using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoopsConditions
{
    class Program
    {
        static void Main(string[] args)
        {
            int i, number = 3;
            int[] tab = new int[10] { -1, -3, -1, -1, 0, -2, -1, 0, -3, 0 };
            for (i = 1; i < 9; ++i) number += tab[i];
            Console.WriteLine("Result: " + number);
            Console.ReadKey();

            int a = 7, b = 5, c;
            do
            {
                b += (a++) + 1;
                a -= (--b) - 3;
                if (b-- > 0) break;
            } while (a != b);
            c = a + b;
            Console.WriteLine("Result: " + c);
            Console.ReadKey();

            int d = 4, e = 2;
            switch (a)
            {
                case 3: d = 0; break;
                case 4: d += e--; break;
                case 5: d++; break;
                default: d -= 3; break;
            }
            Console.WriteLine("Result: " + d);
            Console.ReadKey();

            int j, x = -2;
            for (j = 8; j < 12; j++)
                x += 3;
            Console.WriteLine("Result: " + x);
            Console.ReadKey();

            int m(int b, int a)
            {
                return b - 2 * a + 1;
            }
            int z = m(m(6, 6), m(0, 1));
            Console.WriteLine("Result: " + z);
            Console.ReadKey();

            int x1 = 6, y1 = 2;
            x1 += (x1 / y1 > 6) ? -y1 : -9 + y1 % 2;
            Console.WriteLine("Result: " + x1);
            Console.ReadKey();

            int y = 20;
            if (++y < 6) y += 13;
            else y -= 13;
            Console.WriteLine("Result: " + x);
            Console.ReadKey();

            int g(int a)
            {
                if (a <= 0)
                    return -a;
                else
                    return g(a - 2) + 3;
            }
            int v = 1 - g(10);
            Console.WriteLine("Result: " + v);
            Console.ReadKey();

            int f = 10, result = -19;
            while (f-- > 6)
            {
                if (f % 3 == 0) continue;
                result += (f % 3);
            }
            Console.WriteLine("Result: " + result);
            Console.ReadKey();

            int h = 14 % 5 + 8 % 13 + 17 / 6 + 5 / 12;
            Console.WriteLine("Result: " + h);
            Console.ReadKey();

        }
    }
}

