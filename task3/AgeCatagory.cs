using System;

namespace AgeCategory
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age: ");

            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 13)
            {
                Console.WriteLine("You are a Child.");
            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine("You are a Teenager.");
            }
            else if (age >= 20)
            {
                Console.WriteLine("You are an Adult.");
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
            Console.ReadLine();
        }
    }
}