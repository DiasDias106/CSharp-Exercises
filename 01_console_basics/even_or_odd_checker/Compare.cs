using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace number_parity
{
    internal class Compare
    {
        public static int parity(int i)
        {
            int n = i % 2;
            if (n == 0)
            {
                Console.WriteLine("the number entered is even");
                return n;
            }
            else
            {
                Console.WriteLine("the number entered is odd");
                return n;
            }
        }
    }
}
