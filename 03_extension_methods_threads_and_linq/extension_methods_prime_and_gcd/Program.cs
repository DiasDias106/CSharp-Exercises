using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace extension_methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter 2 numbers");
            int num1 = Convert.ToInt32(Console.ReadLine());
            int num2 = Convert.ToInt32(Console.ReadLine());

            bool show = num1.isPrime();
            int gcd = num1.maxdiv(num2);
            Console.WriteLine($"is the number prime? : {show}");
            Console.WriteLine($"greatest common divisor: {gcd}");

        }
    }
}
