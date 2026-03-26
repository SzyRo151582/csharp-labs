using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Convertions
{
    class Program
    {
        static void Main(string[] args)
        {
            // Converting a number to a fraction
            double number;

            Console.WriteLine("Enter the number you want to convert to a fraction: ");
            number = Convert.ToDouble(Console.ReadLine());

            string[] tab = number.ToString().Split(',');
            int numerator = int.Parse(tab[0] + tab[1]);
            int denominator = Convert.ToInt32(Math.Pow(10, tab[1].Length));

            Console.WriteLine("The fraction is:" + denominator / numerator);

            // The sum of n random numbers from the interval [A, B] that are divisible by 5
            int sum = 0, drawnNumber = 0;
            Random random = new Random();
            do
            {
                drawnNumber = random.Next(21);
                Console.WriteLine("The number drawn: " + drawnNumber);
                if (drawnNumber % 5 == 0) sum += drawnNumber;
            }
            while (sum <= 100);

            Console.WriteLine("The sum of the numbers divisible by 5 in the range from 0 to 20 exceeded 100.");
            Console.WriteLine("This amount is:" + sum);

            //// Print n non-duplicate numbers from a user-defined range
            Console.WriteLine("Enter n: ");
            string read = Console.ReadLine();
            int n = Convert.ToInt32(read);
            int[] array = new int[n];
            int[] arrayHelper = new int[n];

            Console.WriteLine("Enter the start of the range: ");
            read = Console.ReadLine();
            int A = Convert.ToInt32(read);

            Console.WriteLine("Enter the end of the range: ");
            read = Console.ReadLine();
            int B = Convert.ToInt32(read);

            int randomNumber;
            Random random2 = new Random();
            bool duplicate = false;

            for (int x = 0; x < n; x++)
            {
                array[x] = 0;
                arrayHelper[x] = 0;
            }

            for (int x = 0; x < n; x++)
            {
                while (true)
                {
                    duplicate = false;
                    randomNumber = random2.Next(A, B);
                    for (int i = 0; i < n; i++)
                    {
                        if (randomNumber == arrayHelper[i])
                        {
                            duplicate = true;
                            break;
                        }

                    }
                    if (duplicate == false) break;
                }

                array[x] = randomNumber;
                arrayHelper[x] = randomNumber;
            }
            for (int x = 0; x < n; x++) Console.WriteLine("Array[" + x + "] = " + array[x]);

            // Calculating the median from a random sample of m numbers ranging from 0 to 100
            Console.WriteLine("Enter m: ");
            // string read = Console.ReadLine();
            int m = Convert.ToInt32(read);
            int[] arrayOfNumbers = new int[m];
            int randomNumber2 = 0, clipboard = 0, median = 0;

            Random random3 = new Random();

            for (int x = 0; x < m; x++)
            {
                randomNumber2 = random3.Next(101);
                arrayOfNumbers[x] = randomNumber2;
            }

            for (int y = 0; y < m - 1; y++)
            {
                if (arrayOfNumbers[y] > arrayOfNumbers[y + 1])
                {
                    clipboard = arrayOfNumbers[y + 1];
                    arrayOfNumbers[y + 1] = arrayOfNumbers[y];
                    arrayOfNumbers[y] = clipboard;
                }
            }

            for (int x = 0; x < m; x++) Console.WriteLine("arrayOfNumbers[" + x + "] = " + arrayOfNumbers[x]);

            if (m % 2 == 0) median = (arrayOfNumbers[m / 2 - 1] + arrayOfNumbers[m / 2]) / 2;
            else median = arrayOfNumbers[m / 2];

            Console.WriteLine("Median is: " +median);

            // Reading a file and counting the number of characters in the text
            string text = System.IO.File.ReadAllText("data.txt");
            int wordCounter = 0;
            for (int x = 0; x < text.Length; x++)
            {
                if (text[x] != ' ') wordCounter++;
            }

            System.Console.WriteLine("Text from file data.txt = " + text);
            Console.WriteLine("Number of characters in the text: " + wordCounter);

            // Calculation of the sum of prime numbers and their remainders within a range defined by the user
            Console.WriteLine("Enter the start of the range: ");
            // string read = Console.ReadLine();
            int a = Convert.ToInt32(read);
            
            Console.WriteLine("Enter the end of the range: ");
            read = Console.ReadLine();
            int b = Convert.ToInt32(read);
            
            bool isPrime = false;
            int primeSum = 0, otherSum = 0;

            for (int x = a; x < b + 1; x++)
            {
                isPrime = true;
                if (x < 2) isPrime = false;
                else
                for (int i = 2; i <= x / 2; i++)
                {
                    if (x % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime) primeSum += x;
                else otherSum += x;
            }

            Console.WriteLine("Sum of prime numbers: " + primeSum);
            Console.WriteLine("Sum of other numbers: " + otherSum);

            Console.ReadKey();
        }
    }
}

