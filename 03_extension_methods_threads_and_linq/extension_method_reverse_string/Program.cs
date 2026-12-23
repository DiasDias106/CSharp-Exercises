using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace extension_method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter a string");
            string input = Console.ReadLine();
            Console.WriteLine(Mentor.reverse(input));
            Console.ReadLine();
        }
    }
}
