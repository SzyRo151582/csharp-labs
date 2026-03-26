using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

// A simple programme for creating, deleting and managing text files
namespace ReadWrite
{
    class Program
    {
        static List<string> names = new List<string>();
        static void Main(string[] args)
        {
            bool exit = false;

            while (exit != true)
            {
                Console.WriteLine("Choose an option: ");
                Console.WriteLine("1. Add name");
                Console.WriteLine("2. Show names");
                Console.WriteLine("3. Save");
                Console.WriteLine("4. Load");
                Console.WriteLine("5. Sum numbers from file numbers.txt");
                Console.WriteLine("6. Exit");
                int option = int.Parse(Console.ReadLine());
                switch (option)
                {
                    case 1:
                    {
                        AddName();
                        break;
                    }
                    case 2:
                    {
                        ShowNames();
                        break;
                    }
                    case 3:
                    {
                        SaveToFile();
                        break;
                    }
                    case 4:
                    {
                        LoadFromFile();
                        break;
                    }
                    case 5:
                    {
                        SumNumbers();
                        break;
                    }
                    case 6:
                    {
                        Console.WriteLine("Press ENTER to exit.");
                        exit = true;
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("There is no such option.");
                        break;
                    }
                }
            }

            Console.ReadLine();
        }

        private static void SumNumbers()
        {
            int sum = 0;
            FileStream fs = new FileStream("numbers.txt", FileMode.Open);

            StreamReader sr = new StreamReader(fs);
            while (!sr.EndOfStream)
            {
                int x = int.Parse(sr.ReadLine());
                sum = sum + x;
            }
            sr.Close();
            Console.WriteLine(sum);
        }

        private static void LoadFromFile()
        {
            names.Clear();

            FileStream fs = new FileStream("data.txt", FileMode.Open);

            StreamReader sr = new StreamReader(fs);
            while (!sr.EndOfStream)
            {
                names.Add(sr.ReadLine());
            }
            sr.Close();
        }

        private static void SaveToFile()
        {
            FileStream fs = new FileStream("data.txt", FileMode.Create);

            StreamWriter sw = new StreamWriter(fs);
            foreach (string x in names)
            {
                sw.WriteLine(x);
            }
            sw.Close();
        }

        private static void ShowNames()
        {
            foreach (string x in names)
            {
                Console.WriteLine(x);
            }
        }

        private static void AddName()
        {
            Console.WriteLine("Enter the name: ");
            string name = Console.ReadLine();
            names.Add(name);
        }
    }
}
