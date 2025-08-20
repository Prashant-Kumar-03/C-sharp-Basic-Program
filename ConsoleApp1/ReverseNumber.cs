using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp1
{
    class ReverseNumber
    {
        // Static method that returns the reverse of a given number
        public static int GetRev(int n)
        {
            int rev = 0;
            int num = n;
            while (num != 0)
            {
                int rem = num % 10;
                rev = rev * 10 + rem;
                num = num / 10;
            }
            return rev;
        }

        // Optional: method to test it via console input
        public static void Run()
        {
            Console.WriteLine("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            int reversed = GetRev(n);  // calling the get method
            Console.WriteLine($"Reverse of number {n} is {reversed}");
        }
    }
}
