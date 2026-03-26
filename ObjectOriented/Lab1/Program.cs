using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 20;i++)
            {
                Console.WriteLine("Object-oriented programming" + i);
            }
            Console.ReadKey();

            string surmane = "Romanowski";
            int age;
            age = 24;
            double height;
            height = 1.76;
            Console.WriteLine("Surname: "+ surmane + ",age: "+age+",height: "+ height);
            Console.ReadKey();

            int n;
            Console.WriteLine("Enter the length of the side of the square: ");
            n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int o = 1; o <= n; o++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}

