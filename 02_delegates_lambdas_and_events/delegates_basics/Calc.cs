using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    public delegate void operation(int a, int b);
    internal class Calc
    {
      public static void sum(int a, int b)
        {
            int sum = a + b;
            Console.WriteLine($"sum: {sum}");
        }
    }
}
