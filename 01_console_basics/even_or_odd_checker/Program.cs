using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace number_parity
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter a number:");
            int number = Convert.ToInt32(Console.ReadLine());
            Compare.parity(number);
            Console.ReadLine();
        }
    }
}
