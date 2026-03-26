using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fractions
{
    class Frac
    {
        // Values
        private int numerator;
        private int denominator;

        // Properties

        public double NumericValue { get; }

        // Constructor
        public Frac(double number)
        {
            ConvertToFrac(number);
            SimplifyFrac();
            NumericValue = number;
        }

        public Frac(int numerator, int denominator)
        {
            this.numerator = numerator;
            this.denominator = denominator;
            SimplifyFrac();
            NumericValue = ConvertToNumber();

        }

        // Methods
        public void ShowFrac()
        {
            Console.WriteLine(numerator + "/" + denominator);
        }

        public bool ConvertFrac()
        {
            if (numerator != 0)
            {
                int temp = denominator;
                denominator = numerator;
                numerator = temp;
                return true;
            }

            return false;
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int tmp = a;
                a = b;
                b = tmp % b;
            }
            return a;
        }

        private void SimplifyFrac()
        {
            int nwd = GCD(numerator, denominator);

            numerator = numerator / nwd;
            denominator = denominator / nwd;
        }

        private double ConvertToNumber()
        {
            return Math.Round((double)numerator / denominator, 2);
        }

        private void ConvertToFrac(double number)
        {
            string[] tab = number.ToString().Split(',');
            numerator = int.Parse(tab[0] + tab[1]);
            denominator = Convert.ToInt32(Math.Pow(10, tab[1].Length));
        }
    }
}
