using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public delegate void operation(int a, int b);
    public delegate int func(int a, int b);

    internal class Operations
    {
        public static void sum(int a, int b)
        {
            int sum = a + b;
        }

    }
}
