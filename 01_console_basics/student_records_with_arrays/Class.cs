using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student_records
{
    internal class Class
    {
        public string[] Name = new string[5];
        public string[] Classes = new string[5];
        public int[] Grades = new int[5];

        public void data()
        {
            for (int i = 0; i < Name.Length; i++)
            {
                Console.WriteLine("enter a name");
                Name[i] = Console.ReadLine();
                Console.WriteLine("enter the class");
                Classes[i] = Console.ReadLine();
                Console.WriteLine("enter the grade");
                Grades[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < Classes.Length; i++)
            {
                Console.WriteLine($"name: {Name[i]} class: {Classes[i]} grade: {Grades[i]}");
                Console.ReadLine();
            }
        }
    }
}
