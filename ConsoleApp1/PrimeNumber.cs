using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class PrimeNumber
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number");
            int n = int.Parse(Console.ReadLine());
            if (isPrime(n))
            {
                Console.WriteLine("Prime Number");
            }
            else
            {
                Console.WriteLine("Not a Prime Number");
            }

        }
        public static bool isPrime(int n)
        {
            
            if (n <= 1)
            {
                return false;
            }
            if(n == 2)
            {
                return true;
            }
            if (n % 2 == 0)
            {
                return false; ;
            }
            for (int i = 3; i * i <= n; i += 2)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
