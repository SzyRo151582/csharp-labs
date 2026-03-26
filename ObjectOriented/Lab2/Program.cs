using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Student
    {
        public string name;
        public string surname;
        private long pesel;
        internal double scholarship;

        public void Print()
        {
            Console.WriteLine("Name and surname: " + name + " " + surname + ", scholarship: " + scholarship);
        }

        public long GetPesel()
        {
            return pesel;
        }

        public void SetPesel(long pesel)
        {
            if (pesel > 0 && pesel <= 99999999999)
                this.pesel = pesel;
            else
                this.pesel = 1;
        }

    }

    class Person
    {
        public string surname;
        public int age;
        private double height;
        private double weight;
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    weight = 1;
            }
        }

        public double GetHeight()
        {
            return height;
        }

        public void SetHeight(double height)
        {
            if (height > 0 && height < 4)
                this.height = height;
            else
                this.height = 0.1;
        }

        public void SetHeightOn2()
        {
            height = 1 + 0.5;
            height = 2;
        }

        public void PersonData()
        {
            Console.WriteLine("Surname: " + surname + ", age: " + age + ", height: " + height);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Person o = new Person();
            o.surname = "Nowak";
            o.age = 30;

            o.PersonData();

            Person x = new Person();
            x.surname = "Dabrowska";
            x.age = 60;

            x.SetHeight(2.1);
            Console.WriteLine("Height of person x: " + x.GetHeight());

            x.Weight = 70;
            Console.WriteLine("Weight of person x: " + x.Weight);

            x.PersonData();

            Student s1 = new Student();
            s1.name = "Adam";
            s1.surname = "Abacki";
            s1.scholarship = 200.90;
            s1.SetPesel(33462195704);

            Console.WriteLine("Personal ID number of person s1: " + s1.GetPesel());

            Student s2 = new Student();
            s2.name = "Barbara";
            s2.surname = "Babacka";
            s2.scholarship = 350;
            s2.SetPesel(18835280085);

            Console.WriteLine("Personal ID number of person s2: " + s2.GetPesel());

            double s = s1.scholarship + s2.scholarship;
            Console.WriteLine("Scholarship's sum: " + s);
            Console.ReadKey();
        }
    }
}

