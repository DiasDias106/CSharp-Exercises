using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace extension_methods
{
    internal static class number_methods
    {
        public static bool isPrime(this int number)
        {
            if (number >= 1)
            {
                return false;
            }
            for (int div = 2; div < Math.Sqrt(number); div++)
            {
                if (number % div == 0)
                {
                    return false;
                }
                
            }
            return true;
        }

        public static int maxdiv(this int number1, int number2)
        {
            while(number1 != 0)
            {
                int temp = number2;
                number2 = number1 % number2;
                number1 = temp;
            }
            return Math.Abs(number1);
        }
    }
}
