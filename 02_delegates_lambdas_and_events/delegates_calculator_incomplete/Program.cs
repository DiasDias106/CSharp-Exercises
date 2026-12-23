using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegates_and_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            operation handler = Delegates.sum;
            handler += delegate(string a, int b)
            {
                if (b == 0 && a == "") 
                {
                    Console.WriteLine("invalid values");
                    return -1;
                }
                else
                {
                    int c = Convert.ToInt32(a);
                    Console.WriteLine($"multiplication: {c * b}");
                    return c * b;
                }
            };
            handler("50", 10);
            Console.ReadLine();
        }
    }
}
