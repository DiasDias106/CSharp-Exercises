using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace store_discounts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Store client1 = new Store();
            Console.WriteLine("enter the amount");
            float q = Convert.ToInt32(Console.ReadLine());
            client1.applyDiscount(q);
            Console.ReadKey();
        }
    }
}
