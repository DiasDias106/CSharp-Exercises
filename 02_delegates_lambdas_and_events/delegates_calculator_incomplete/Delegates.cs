using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegates_and_calculator
{
    public delegate void textDelegate(string n, string f);
    public delegate int operation(string n, int t);
    public delegate int charges(int h, int j);
    internal class Delegates
    {
        public static int sum(string n,int t)
        {
            int y= Convert.ToInt32(n);
            int sum = y + t;
            Console.WriteLine(sum);
            return sum;
        }
        public static void operate(int h,int j)
        {
            Console.WriteLine("basic math operations");
            string op = Console.ReadLine();
            charges top;
            Console.WriteLine("enter a number");
            int po = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter another number");
            int pa = Convert.ToInt32(Console.ReadLine());
            switch (op)
            {
                case "+":
                    top = (h,j) => h + j;
                    break;
            }

        }
    }
}
