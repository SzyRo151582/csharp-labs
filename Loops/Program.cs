using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    class Program
    {
        static void Main(string[] args)
        {
            // A loop that calculates the children's money after a specified period of time
            int alice = 0;
            int beatha = 0;
            int money = 20;

            alice = alice + money;
            money = (int)(money * 1.1);

            for(int i = 0; i < 29; i++)
            {
                if (alice > beatha)
                {
                    beatha = beatha + money;
                    money = (int)(money * 1.1);
                }
                else
                {
                    alice = alice + money;
                    money = (int)(money * 1.1);
                }
            }

            Console.WriteLine("After 30 days, Alice's portfolio contains: " + alice);
            Console.WriteLine("After 30 days, Beatha's portfolio contains: " + beatha);
            Console.ReadKey();

            // Displaying a specific number of digits from the Fibonacci sequence
            Console.WriteLine("How many numbers in the Fibonacci sequence should I display: ");
            int howMuch = int.Parse(Console.ReadLine());

            int previous = -1;
            int next = 1;

            Console.WriteLine("Your Fibonacci sequence looks like this: ");

            for (int i = 0; i < howMuch; i++)
            {
                int suma = previous + next;

                previous = next;
                next = suma;

                Console.Write(next + " , ");
            }

            Console.ReadKey();
        }
    }
}
