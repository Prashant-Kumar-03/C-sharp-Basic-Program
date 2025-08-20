using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp1
{


    class Palindrome
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            int x = ReverseNumber.GetRev(n);  

            if (n == x)
            {
                Console.WriteLine($"{n} is a palindrome.");
            }
            else
            {
                Console.WriteLine($"{n} is not a palindrome.");
            }
        }
    }
}
