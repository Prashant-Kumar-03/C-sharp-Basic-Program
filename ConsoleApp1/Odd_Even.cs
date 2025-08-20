using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Odd_Even
    {
        public static void Run()
        {
            Console.WriteLine("Enter a Number: ");
            int n = int.Parse(Console.ReadLine());
            if (n % 2 == 0)
            {
                Console.WriteLine(n + " is even");

            }
            else
            {
                Console.WriteLine(n + " is odd");
            }
        }
    }
}
