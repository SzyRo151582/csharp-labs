using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class Math
    {
        public delegate int Delegate(int a, int b);

        public int Addition(int a, int b)
        {
            return a + b;
        }

        public int Subtraction(int a, int b)
        {
            return a - b;
        }
    }

    interface IGame
    {
        void Win();
        void Lost();
    }

    class Mario : IGame
    {
        public void Win()
        {
            Console.WriteLine("The princess has been rescued!");
        }

        public void Lost()
        {
            Console.WriteLine("That's the end of it!");
        }
    }

    class Tetris : IGame
    {
        public void Win()
        {
            Console.WriteLine("The board is clear!");
        }

        public void Lost()
        {
            Console.WriteLine("The board is full!");
        }
    }

    class Person
    {
        public string name;
        public string surname;
        public long pesel;

        [Obsolete("This method is deprecated – please use ShowPesel()")]
        public void Pesel()
        {
            Console.WriteLine(pesel);
        }

        public void ShowPesel()
        {
            Console.WriteLine("This person’s National Insurance number is: " + pesel);
        }
    }

    class Student : Person
    {
        public int index;
        public string field;
    }

    abstract class Animal
    {
        public abstract void Sound();

        public void Sleep()
        {
            Console.WriteLine("zzzzz.....");
        }
    }

    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("woof woof");
        }
    }

    class Cat : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Meow!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            s.name = "Jan";
            s.surname = "Kowalski";
            s.pesel = 12345678901;
            s.index = 1234;
            s.field = "Computer Science";

            s.ShowPesel();
            s.Pesel();

            Animal p = new Dog();
            Animal k = new Cat();

            p.Sound();
            k.Sound();

            Math m = new Math();

            Math.Delegate add = new Math.Delegate(m.Addition);
            Math.Delegate subtract = new Math.Delegate(m.Subtraction);

            Console.WriteLine("6 + 8 = " + add(6, 8));
            Console.WriteLine("13 - 7 = " + subtract(13, 7));

            Mario m2 = new Mario();
            Tetris t = new Tetris();

            m2.Win();
            t.Lost();

            Dog d = new Dog();
            d.Sleep();
            d.Sound();

            Console.ReadKey();
        }
    }
}

