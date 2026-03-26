using System;

namespace MaxMin
{
    class Program
    {
        static void Main(string[] args)
        {
            int n, numbers, max, min;

            Console.WriteLine("Enter the number of items you wish to enter: ");
            n = int.Parse(Console.ReadLine());

            Console.Write("Enter the number: ");
            numbers = int.Parse(Console.ReadLine());

            max = numbers;
            min = numbers;

            for (int i = 1; i < n; i++)
            {
                Console.Write("Enter another number: ");
                numbers = int.Parse(Console.ReadLine());
                if (numbers > max) max = numbers;
                if (numbers < min) min = numbers;
            }

            Console.WriteLine("The highest number:{0}\nThe lowest number:{1}", max, min);

            Console.ReadLine();
        }
    }
}
