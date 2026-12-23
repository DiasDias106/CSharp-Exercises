using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculator");
            Console.WriteLine("enter the operation you want to run");
            string op = Console.ReadLine();
            int x = 2, y = 3;
            func f = null;
            switch (op)
            {
                case "+":
                    f = (a, b) => a + b;
                    break;
                case "-":
                    f = (a, b) => a - b;
                    break;
                case "*":
                    f = (a, b) => a * b;
                    break;
                case "/":
                    f = (a, b) => a / b;
                    break;
                default:
                    Console.WriteLine("invalid operation");
                    break;
            }

                    if (f != null) { f(x, y); }
                    Console.WriteLine(f(x,y));
                    Console.ReadLine();
            }
        }
    }
