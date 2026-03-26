using System;

namespace GuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int fate = rnd.Next(101);

            Console.WriteLine("Guess a number between 1 and 100: ");
            int number = int.Parse(Console.ReadLine());

            if (number > fate)
            {
                Console.WriteLine("too high");
            }
            else if (number < fate)
            {
                Console.WriteLine("too low");
            }
            else if (number == fate)
            {
                Console.WriteLine("You guessed!");
            }
        }
    }
}
