using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class NoOfDigits
    {
        public static void Run() 
        {
            Console.WriteLine("Enter a Number:");
            int n = int.Parse(Console.ReadLine());
            int temp = n;
            int num = 0;
            while (temp != 0) 
            {
                num++;
                temp=temp/10;
            }
            Console.WriteLine("the no. of digits in {0} is {1}", n, num);

        
        }
    }
}
