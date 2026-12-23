using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personal_data_sheet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Data person1 = new Data("To kim",1 , 18 ,"mercenary");
            person1.show();
            Console.ReadLine();
        }
    }
}
