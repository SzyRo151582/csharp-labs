using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Recursion
namespace Recursion
{
    class Program
    {
        static int MyRec(int n)
        {
            if (n == 0)
            {
                return 2;
            }
            else
            {
                return 2 * MyRec(n - 1) + 1;
            }
        }

        static int MyRec2(int n)
        {
            if (n == 0) return 2;
            else if (n % 2 == 0) return 2 * MyRec2(n - 1);
            else return 2 + MyRec2(n - 1);
        }

        static long Fibo(long n)
        {
            if (n == 0) return 0;
            else if (n == 1) return 1;
            else return Fibo(n - 1) + Fibo(n - 2);
        }

        static ulong FibFast(ulong n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            if (n == 2) return 1;

            if (n % 2 == 0)
            {
                return (FibFast(n / 2 + 1) * 2 - FibFast(n / 2)) * FibFast(n / 2);
            }
            else
            {
                return FibFast(n / 2) * FibFast(n / 2) + FibFast(n / 2 + 1) * FibFast(n / 2 + 1);
            }

        }

        static string SumDigits(string number)
        {
            if (number.Length == 1)
            {
                return number;
            }

            int sum = 0;

            foreach (char x in number)
            {
                sum = sum + int.Parse(x.ToString());
            }

            return SumDigits(sum.ToString());

        }

        static void Main(string[] args)
        {
            // Function test
            Console.WriteLine("Enter n value: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine(MyRec(n));

            // Calculating the value of a recursive function
            Console.WriteLine("Enter n2 value: ");
            int n2 = int.Parse(Console.ReadLine());

            Console.WriteLine(MyRec2(n2));

            // The Fibonacci sequence
            Console.WriteLine(FibFast((ulong)n));

            // Summing the digits in a string until a single digit is obtained
            Console.WriteLine("Enter the number: ");
            string number = Console.ReadLine();

            Console.WriteLine(SumDigits(number));
        }
    }
}

