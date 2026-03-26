using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functions2
{
    class Program
    {
        // Adding numbers when the number 5 is entered for the third time
        static int SumNumbers5ThirdTime()
        {
            int sum = 0;

            int counter = 0;
            while (counter != 3)
            {
                Console.WriteLine("Enter the number: ");
                int number = int.Parse(Console.ReadLine());
                if (number == 5)
                {
                    counter++;
                }
                sum = sum + number;
            }

            return sum;
        }

        static string ConvertToString(int number, int basis)
        {
            string result = "";

            result = Convert.ToString(number, basis);

            return result;

        }

        static int ConvertToInt(string number, int basis)
        {
            int result = Convert.ToInt32(number, basis);

            return result;

        }
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            Dictionary<string, int> dictNames = new Dictionary<string, int>();

            names.Add("jan");
            names.Add("anna");
            names.Add("tomek");
            names.Add("wojtek");
            names.Add("maria");
            names.Add("jan");
            names.Add("wojtek");
            names.Add("wojtek");
            names.Add("jan");

            foreach(string item in names)
            {
                if (dictNames.ContainsKey(item))
                {
                    dictNames[item]++;
                }
                else
                {
                    dictNames.Add(item, 1);
                }
            }

            dictNames.Add("jan", 0);

            foreach(string item in dictNames.Keys)
            {
                Console.WriteLine("{0}: {1}", item, dictNames[item]);
            }

            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();

            for(int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    Console.WriteLine("{0}: index = {1}",name,i);
                }
            }

            // Counting how many of each digit there are in a number
            Console.WriteLine("Enter the number: ");
            string number = Console.ReadLine();
            Dictionary<char, int> dictChars = new Dictionary<char, int>();

            foreach (char x in number)
            {
                if (dictChars.ContainsKey(x))
                {
                    dictChars[x]++;
                }
                else
                {
                    dictChars.Add(x, 1);
                }

            }

            foreach (char item in dictChars.Keys)
            {
                Console.WriteLine("{0}: {1}", item, dictChars[item]);
            }

            Console.ReadLine();
        }
    }
}
