using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    class Unit
    {
        public int attack;
        public int defense;
        protected int health;
    }

    class Shooter : Unit
    {
        public int arrows;

        public void Bonus(int p)
        {
            attack = attack + p;
        }

        public Shooter(int attack, int defense, int health, int arrows)
        {
            this.attack = attack;
            this.defense = defense;
            this.health = health;
            this.arrows = arrows;
        }
    }

    class Mage : Unit
    {
        public int mana;

        public void Print()
        {
            Console.WriteLine("Unit statistics - attack: " + attack + " defense: " + defense + " health points: " + health + " mana: " + mana);
        }

        public Mage(int attack, int defense, int health, int mana)
        {
            this.attack = attack;
            this.defense = defense;
            this.health = health;
            this.mana = mana;
        }
    }

    class Person
    {
        public string name;
        public string surname;
        public long pesel;

        public virtual void PrintData()
        {
            Console.WriteLine("Name: " + name + " ,surname: " + surname);
        }
    }

    class Student : Person
    {
        public int index;
        public string field;

        public override void PrintData()
        {
            Console.WriteLine("Surname: " + surname + " ,index number: " + index);
        }
    }

    class Bank
    {
        public delegate double Del(double a, double b);

        public double Capitalization(double account, double percentage)
        {
            return account + account * percentage;
        }

        public double Transfer(double account, double amount)
        {
            return account + amount;
        }
    }

    interface IBuilding
    {
        void PrintAddress();
        void Destroy();
        void Build(string street, int number);
    }

    class FarmBuilding : IBuilding
    {
        public string street;
        public int number;
        protected string owner;

        public void PrintAddress()
        {
            Console.WriteLine("Street: " + street + " ,number: " + number);
        }

        public void Destroy()
        {
            Console.WriteLine("The building has been demolished.");
        }

        public void Build(string street, int number)
        {
            this.street = street;
            this.number = number;
        }
    }

    class School : IBuilding
    {
        public string street;
        public int number;
        private string type;

        public void PrintAddress()
        {
            Console.WriteLine("Street: " + street);
        }

        public void Destroy()
        {
            Console.WriteLine("The school was demolished.");
        }

        public void Build(string street, int number)
        {
            type = "Secondary school";
            this.street = street;
            this.number = number;
        }

        public string Type
        {
            get
            {
                return type;
            }

            set
            {
                if (type == "Secondary school")
                    type = "Secondary school";
                else
                    type = "Technical college";
            }
        }
    }

    abstract class Worker
    {
        public string surname;
        public int salary;

        public void Print()
        {
            Console.WriteLine("Surname: " + surname + " ,salary: " + salary);
        }

        public abstract double PayRise();
    }

    class Manager : Worker
    {
        public override double PayRise()
        {
            salary = (int)(salary * 1.25);
            return salary;
        }
    }

    class Management : Worker
    {
        public override double PayRise()
        {
            salary = salary * 2;
            return salary;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Shooter orc = new Shooter(20, 30, 400, 5);
            Mage gandalf = new Mage(10, 15, 200, 40);

            orc.Bonus(4);
            Console.WriteLine("The orc's attack is now: " + orc.attack);
            gandalf.Print();

            Console.ReadKey();

            Person a = new Person();
            Student b = new Student();

            a.name = "Adam";
            a.surname = "Abacki";

            b.name = "Barbara";
            b.surname = "Babacka";
            b.index = 12345;

            a.PrintData();
            b.PrintData();

            Console.ReadKey();

            Bank bank = new Bank();

            Bank.Del capitalize = new Bank.Del(bank.Capitalization);
            Bank.Del transfer = new Bank.Del(bank.Transfer);

            Console.WriteLine("Account: " + capitalize(4000, 0.2));
            Console.WriteLine("Account: " + transfer(5000, -1300));

            Console.ReadKey();

            FarmBuilding g = new FarmBuilding();
            g.Build("Pomorska", 3);
            g.PrintAddress();
            g.Destroy();

            School s = new School();
            s.Build("Warszawska", 34);
            s.Type = "Technical college";
            s.PrintAddress();
            Console.WriteLine("Type: " + s.Type);
            s.Destroy();

            Console.ReadKey();

            Manager m = new Manager();
            m.surname = "Abacki";
            m.salary = 5000;

            Management z = new Management();
            z.surname = "Babacka";
            z.salary = 5000;

            m.PayRise();
            m.Print();
            z.PayRise();
            z.Print();

            Console.ReadKey();
        }
    }
}

