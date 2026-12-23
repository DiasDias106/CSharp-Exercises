using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq_exercises
{
    internal class Student
    {
        public int Num { get; set; }
        public String Name { get; set; }
        public String Class { get; set; }

        public override string ToString()
        {
            return $"{Num} - {Name} Class: {Class}";
        }
    }

    public class Exam
    {
        public int Num { get; set; }
        public String Subject { get; set; }

        public int Grade { get; set; }

        public override string ToString()
        {
            return $" Student:{Num} disc:{Subject} Grade:{Grade}";
        }
    }
    internal class DB
    {
    }
}
