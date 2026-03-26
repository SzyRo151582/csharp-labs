using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    class Program
    {
        static void ShowArray(int[] tab)
        {
            foreach (int x in tab)
            {
                Console.Write("{0},", x);
            }
            Console.WriteLine();
        }

        static void AddNumberToArray(int[] tab, int n)
        {
            for (int i = 0; i < tab.Length; i++)
            {
                tab[i] = tab[i] + n;
            }

        }

        static void Main(string[] args)
        {
            // Creating a number array and performing basic arithmetic operations on it
            Random rnd = new Random();
            int n;

            Console.WriteLine("Enter the number of elements in the array: ");
            n = int.Parse(Console.ReadLine());
            int[] tab = new int[n];

            for (int i = 0; i < n; i++)
            {
                tab[i] = rnd.Next(0, 20);
            }

            ShowArray(tab);
            Console.WriteLine(tab.Length);
            Console.WriteLine(tab.Max());
            Console.WriteLine(tab.Sum());
            Console.WriteLine(tab.Contains(5));
            Array.Sort(tab);
            ShowArray(tab);
            Array.Reverse(tab);
            ShowArray(tab);


            // Performing an operation on a random n-element array
            Random rnd2 = new Random();
            int n2;

            Console.WriteLine("Enter the number of elements in the array: ");
            n2 = int.Parse(Console.ReadLine());
            int[] tab2 = new int[n];

            for (int i = 0; i < n; i++)
            {
               tab2[i] = rnd2.Next(0, 20);
            }
            ShowArray(tab);

            int sum = tab2[0];
            for (int i = 1; i < n; i++)
            {
                sum += tab2[i];
                tab2[i] = sum;
            }
            ShowArray(tab2);
        }
    }
}

