using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Fibonacci
    {
        public static void Run()
        {
            Console.WriteLine("Enter a Number: ");
            int n1 = int.Parse(Console.ReadLine());
            int x = 0;
            int y = 1;
            if (x <= n1) Console.Write(x + " ");
            if (y <= n1) Console.Write(y + " ");
            int i = x + y;
            while (i<=n1) 
            {
                Console.Write(i + " ");
                x = y;
                y = i;
                i = x + y;
            }

        } 
    }
}
