using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace delegates_and_lambdas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("several operations");
            Console.WriteLine("enter a number");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter another number");
            int y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the operation");
            string op = Console.ReadLine();
            func sefe;
            switch(op)
            {
                case "+":
                    sefe = (a, b) => a + b;
                    break;
                case "-":
                    sefe = (a,b) => a - b;
                    break;
                case "*":
                    sefe = (a,b) => a * b;
                    break;
                case "/":
                    sefe = (a,b) => (a / b);
                    break;
                case "%":
                    sefe = (a, b) => a % b;
                    break;
                default:
                    Console.WriteLine("invalid operation");
                    break;
            }
            if (sefe != null) { Console.WriteLine(sefe(x, y)); }
        }
    }
}
