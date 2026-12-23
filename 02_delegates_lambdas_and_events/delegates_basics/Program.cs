using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            operation dlg = Calc.sum;
            //dlg += delegate (int x, int y)
            //{
            //    int multi = x * y;
            //    Console.WriteLine($"multiplication: {multi}");
            //};
            dlg += (x, y) => { Console.WriteLine($"multiplication: {x * y}"); };
            dlg(7, 4);
            Console.ReadKey();
        }
    }
}
