using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Armstrong
    {
        public static void Run()
        {
            Console.WriteLine("Enter a Number: ");
            string num = Console.ReadLine();
            int len = num.Length;
            int n = int.Parse(num);
            int sum = 0;

            int temp = n;
            while (temp != 0)
            {
                int rem = temp % 10;
                sum = sum + (int)Math.Pow(rem, len);
                temp = temp / 10;
            }
            if (sum == n)
            {
                Console.WriteLine(n + " is an armstrong number");

            }
            else
            {
                Console.WriteLine(n + " is not an armstrong number");
            }
        }

    }
}
