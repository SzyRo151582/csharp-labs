using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    class Game
    {
        public string title;
        public double price;
        private int pegi;
        public static int stock = 0;

        public Game()
        {
            stock++;
        }

        public static void ChangeState(int n)
        {
            stock = stock + n;
        }

        public Game(string title, double price, int pegi)
        {
            this.title = title;
            if (price > 0)
                this.price = price;
            else
                price = 0;

            if (pegi > 18)
                pegi = 18;
            else if (pegi < 3)
                pegi = 3;
            else
                this.pegi = pegi;
        }

        ~Game()
        {
            Console.WriteLine("The end of the game titled: " + title);
        }

    }

    struct Address
    {
        public string street;
        public int number;
        public string city;

        public void Print()
        {
            Console.WriteLine("Address details: " + street + ", " + number + ", " + city);
        }
    }

    class Worker
    {
        public string surname;
        private int salary;

        public int Salary
        {
            get
            {
                return salary;
            }
            set
            {
                Console.WriteLine("Enter your password: ");
                string password = Console.ReadLine();
                if (password == "secret123")
                    salary = 10000;
                else
                    salary = 0;
            }
        }
    }

    static class Caption
    {
        public static void Shorten(string word)
        {
            word = word.Remove(word.Length - 1);
            Console.WriteLine("The abbreviated form, with the last character omitted, looks like this: " + word);
        }

        public static void Lengthen(string word, char letter)
        {
            Console.WriteLine("The extended character looks like this: " + word + "" + letter);
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Address adres1 = new Address();
            adres1.street = "Wojtasiewicza";
            adres1.number = 28;
            adres1.city = "Warsaw";

            Address adres2 = new Address();
            adres2 = adres1;
            adres2.street = "Grunwaldzka";

            adres1.Print();
            adres2.Print();

            Console.ReadKey();


            Worker p = new Worker();
            p.surname = "Nowak";
            p.Salary = 10000;
            Console.WriteLine("Surname: " + p.surname+ ", salary: "+ p.Salary);

            Console.ReadKey();

            Game a = new Game();
            Game b = new Game();
            Game c = new Game();
            Console.WriteLine("Stock levels are as follows: " + Game.stock);

            Game.ChangeState(10);
            Console.WriteLine("Stock levels are as follows: " + Game.stock);

            Console.ReadKey();

            Caption.Shorten("words");
            Caption.Lengthen("pyramid", 's');

            Console.ReadKey();

        }
    }
}
