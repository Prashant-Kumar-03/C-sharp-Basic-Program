using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Swap
    {
        public static void Run()
        {
            Console.WriteLine("Enter two numbers (press enter after each number):");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"Now Numbers are a={a} and b={b}");
            a = a + b;
            b = a - b;
            a = a - b;
            Console.WriteLine($"After Swapping, Numbers are a= {a} and b={b}");
        }
    }
}
