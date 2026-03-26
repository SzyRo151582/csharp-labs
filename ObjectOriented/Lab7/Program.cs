using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    class Complex
    {
        double real;
        double imaginary;

        public Complex(double real, double imaginary)
        {
            this.imaginary = imaginary;
            this.real = real;
        }

        public static Complex operator +(Complex x, Complex y)
        {
            double realSum = x.real + y.real;
            double imaginarySum = x.imaginary + y.imaginary;

            return new Complex(realSum, imaginarySum);
        }

        public static bool operator ==(Complex x, Complex y)
        {
            if (x.real == y.real && x.imaginary == y.imaginary)
                return true;
            else
                return false;
        }

        public static bool operator !=(Complex x, Complex y)
        {
            if (x.real == y.real && x.imaginary == y.imaginary)
                return false;
            else
                return true;
        }

        public override string ToString()
        {
            return "(" + real + " " + imaginary + "i)";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Complex a = new Complex(2, 3);
            Complex b = new Complex(4, 5);

            Console.WriteLine(a);
            Console.WriteLine("Sum a + b = " + (a + b));

            if (a == b)
                Console.WriteLine("The numbers a and b are equal.");
            else
                Console.WriteLine("These aren't the same numbers.");

            Console.ReadKey();
        }
    }
}

