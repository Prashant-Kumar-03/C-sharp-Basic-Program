using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Factorial
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            if (n < 0)
            {
                Console.WriteLine("Negative Number!! Invalid Input.");
                return;
            }
            int fact = 1;
            for (int i = 1; i < n+1; i++) 
            {
                fact = fact * i;
            }   
            Console.WriteLine($"factorial of {n} is {fact}");
        }
    }
}
