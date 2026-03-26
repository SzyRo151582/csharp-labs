using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pesel
{
    class Program
    {
        static void Main(string[] args)
        {
            long pesel; 
            int peselNum;
            
            Console.Write("Enter National Insurance number: ");
            pesel = long.Parse(Console.ReadLine());

            if (pesel != 11) Console.WriteLine("That won't be a valid National Insurance number!");
            if (pesel == 11)
            {
                for (int i = 1; i== pesel; i++)
                {
                    Console.WriteLine("Enter the "+i , "digit of the National Insurance Number: ");
                    peselNum = int.Parse(Console.ReadLine());
                }
            }

            // Checking, if National Insurance number is correct
            Console.WriteLine("Enter your National Insurance number: ");
            string yourPesel = Console.ReadLine();
            int checksum = 0, number = 0, counter = 0;
            int[] multiplicationArray = new int[11];
            bool elevenDigits = false, allAreNumbers = false;
            multiplicationArray[0] = 1;
            multiplicationArray[1] = 3;
            multiplicationArray[2] = 7;
            multiplicationArray[3] = 9;
            multiplicationArray[4] = 1;
            multiplicationArray[5] = 3;
            multiplicationArray[6] = 7;
            multiplicationArray[7] = 9;
            multiplicationArray[8] = 1;
            multiplicationArray[9] = 3;

            if (yourPesel.Length != 11) Console.WriteLine("That’s not a personal identification number because it doesn’t have 11 digits!");
            else elevenDigits = true;

            if (elevenDigits)
            {
                for (int x = 0; x < yourPesel.Length; x++)
                {
                    if (!(yourPesel[x] > 47 && yourPesel[x] < 58))
                        counter++;
                }

                if (counter == 0) allAreNumbers = true;
                else Console.WriteLine("That’s not a personal identification number because one of the characters isn’t a number!");
            }

            if (elevenDigits && allAreNumbers)
            {
                for (int x = 0; x < 10; x++)
                {
                    number = Convert.ToInt32(char.ToString(yourPesel[x]));
                    checksum += (number * multiplicationArray[x]);
                }
                if (checksum > 9)
                {
                    number = checksum % 10;
                    checksum = 10 - number;
                }

                if (checksum == Convert.ToInt32(char.ToString(yourPesel[10])))
                    Console.WriteLine("The string consists of 11 digits and the checksum is correct, so the personal identification number is valid!");
                else Console.WriteLine("The string has 11 digits, but the checksum doesn't add up, so it's not a National Insurance number!");
            }
        }
    }
}

