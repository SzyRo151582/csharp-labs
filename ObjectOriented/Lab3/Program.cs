using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{

    struct Person
    {
        public string name;
        public string surname;
        public int age;

        public void PrintPerson()
        {
            Console.WriteLine(name + " " + surname + " age: " + age);
        }
    }

    class Film
    {
        public string title;
        public double duration;
        private int year;
        public static double classVersion;

        public static void Help()
        {
            Console.WriteLine("The `Film` class has 3 fields, 1 property, 2 constructors and 1 destructor.");
        }


        public int Year
        {
            get { return year; }
            set 
            {
                if (value > 1800)
                    year = value;
                else
                    year = -1;
            }
        }

        public Film()
        {
            title = "Without title";
            duration = 1;
            year = 1800;
        }

        public Film(string title, double duration, int year)
        {
            this.title = title;
            if (duration > 0)
                this.duration = duration;
            else
                this.duration = 0;
            this.year = year;
        }

        ~Film()
        {
            Console.WriteLine("I'm deleting a film called: " + this.title);
            Console.ReadKey();
        }
    }

    static class Geometry
    {
        public static void CalculateSquareArea(int a)
        {
            Console.WriteLine("The area of a square with side length " + a + " is: " + (a * a));
        }
        public static void CalculateRectangleArea(int a, int b)
        {
            Console.WriteLine("The area of a rectangle with sides length " + a + " and " + b + " is: " + (a * b));
        }

        public static int classVersion = 1;
    }



    class Program
    {
        static void Main(string[] args)
        {
            Film sw = new Film("Star Wars", 3.5, 1976);
            Console.WriteLine("Title: "+ sw.title + ", duration: "+ sw.duration);
            
            sw.Year = 1977;
            Console.WriteLine("Year: " + sw.Year);

            Film av = new Film();
            av.title = "Avatar";
            av.duration = -80;
            Console.WriteLine("Title: " + av.title + ", duration: " + av.duration);

            Film.classVersion = 2.1;
            Film.Help();
            Console.WriteLine("Class version: " + Film.classVersion);
            Console.ReadKey();

            Person o = new Person();
            o.name = "Adam";
            o.surname = "Abacki";
            o.age = 40;

            Person s = new Person();
            s = o;
            s.name = "Alojzy";

            s.PrintPerson();
            o.PrintPerson();

            Console.ReadKey();

            Geometry.CalculateSquareArea(5);
            Geometry.CalculateRectangleArea(7, 8);

            Console.ReadKey();
        }
    }
}

