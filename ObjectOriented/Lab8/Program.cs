using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab8
{
    class Fraction
    {
        int numerator;
        int denominator;

        public Fraction(int numerator, int denominator)
        {
            this.numerator = numerator;
            this.denominator = denominator;
        }

        public static Fraction operator +(Fraction x, Fraction y)
        {
            int numeratorSum;
            int denominatorSum;
            if (x.denominator == y.denominator)
            {
                numeratorSum = x.numerator + y.numerator;
                denominatorSum = x.denominator;
                return new Fraction(numeratorSum, denominatorSum);
            }
            else
            {
                numeratorSum = x.denominator * y.numerator + y.denominator * x.numerator;
                denominatorSum = y.denominator * x.denominator;
                return new Fraction(numeratorSum, denominatorSum);
            }
        }

        public override string ToString()
        {
            return numerator + " / " + denominator;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Fraction a = new Fraction(3, 4);
            Fraction b = new Fraction(2, 5);

            Console.WriteLine(a);
            Console.WriteLine("The sum of the fractions a and b is: " + (a + b));

            Console.ReadKey();
        }
    }
}

