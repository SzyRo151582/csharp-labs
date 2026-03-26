using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Operations
{
    class Program
    {
        static void Main()
        {
            // Display the entered text
            string name;
            string secondname;

            Console.WriteLine("Enter your name: ");
            name = Console.ReadLine();

            Console.WriteLine("Enter your surname: ");
            secondname = Console.ReadLine();

            Console.WriteLine("Hello {0} {1} " , name, secondname);

            // Sum of two integers
            int number1;
            int number2;

            Console.WriteLine("Enter first number: ");
            number1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number: ");
            number2 = int.Parse(Console.ReadLine());

            int sum = number1 + number2;
            Console.WriteLine("Sum:" + sum);

            // Compute the area and circumference of a circle based on user-provided data
            Console.WriteLine("Enter the radius: ");
            double r = double.Parse(Console.ReadLine());

            double p = Math.Round(Math.PI * Math.Pow(r, 2),2);
            double o = Math.Round(2 * Math.PI * r, 2);

            Console.WriteLine("Area: {0} \nCircumference: {1}", p, o);

            // Check if number is odd or even
            int number;
            Console.WriteLine("Enter the number: ");
            number = int.Parse(Console.ReadLine());

            if(number%2 == 0)
            {
                Console.WriteLine("even");
            }
            else
            {
                Console.WriteLine("odd");
            }

            // Check if number is positive or negative
            int num;
            if(int.TryParse(Console.ReadLine(), out num))
            {
                if (num > 0) Console.WriteLine("positive");
                if (num == 0) Console.WriteLine("zero");
                if (num < 0) Console.WriteLine("negative");
            }
            else
            {
                Console.WriteLine("wrong value");
            }


            // Checking whether a number entered via the keyboard falls within the range[A, B]
            int num2 = int.Parse(Console.ReadLine());
            int A = int.Parse(Console.ReadLine());
            int B = int.Parse(Console.ReadLine());
            if (num2 >= A && num2 <= B)
                Console.WriteLine("Belongs to");
            else
                Console.WriteLine("Not belongs to");

            // Printing the value the appropriate number of times
            string name2;
            Console.WriteLine("Enter the name: ");
            name2 = Console.ReadLine();

            Console.WriteLine("Enter the number of repetitions:  ");
            int n = int.Parse(Console.ReadLine());

            for(int i=0;i<n;i++)
            {
                Console.WriteLine(" {0}. Hello {1} ", i+1, name2);
            }

            // Calculate the sum of n integers entered via the keyboard
            int n2;
            int sum2 = 0;
            int number3;
            Console.WriteLine("Enter the number of numbers: ");
            n2 = int.Parse(Console.ReadLine());
            for(int i=0;i<n2;i++)
            {
                Console.WriteLine("Enter the number: ");
                number3 = int.Parse(Console.ReadLine());
                sum2 = sum2 + number3;
            }

            Console.WriteLine("Result: " + sum2);

            // Print the largest and smallest of the n integers entered via the keyboard
            int n3, x, max, min;
            Console.WriteLine("Enter the number of numbers you want to enter:");
            n3 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the first number:");
            x = int.Parse(Console.ReadLine());

            max = x;
            min = x;
            for (int i = 1; i < n3; i++)
            {
                Console.WriteLine("Enter the next number:");
                x = int.Parse(Console.ReadLine());
                if (x > max) max = x;
                if (x < min) min = x;
            }
            Console.WriteLine("Maximum:" + max);
            Console.WriteLine("Minimum:" + min);

            // The sum of the numbers entered up to the point where 0 is entered for the third time
            int number4;
            int sum3 = 0;
            int counter = 0;

            while(counter!=3)
            {
                Console.WriteLine("Enter the number: ");
                number4 = int.Parse(Console.ReadLine());
                sum3 = sum3 + number4;
                if(number4==0)
                {
                    counter++;
                }
            }

            Console.WriteLine("sum of numbers: " + sum3);
        }
    }
}
