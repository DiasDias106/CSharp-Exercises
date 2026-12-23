using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Linq_report
{
    public class Student
    {
        [Key]
        [Range(maximum: 1000, minimum: 1, ErrorMessage = "Invalid number")]
        public int Num { get; set; }
        public string Name { get; set; }
        public string Class { get; set; }

        public override string ToString()
        {
            return $"Num:{Num,3}\tNome:{String.Format("{0,-34}",Name)}\tTurma:{Class,2}";
        }

    }

    public class Grade
    {
        public int Num { get; set; }
        public string Subject { get; set; }
        public int Nivel { get; set; }

        public override string ToString()
        {
            return $"Num:{Num}\t\tDisciplina:{Subject}\t\tGrade:{Nivel.ToString("00")}";
        }
    }
    internal class DB
    {
        public List<Student> students;
        public List<Grade> grades;
        public DB()
        {
            students = new List<Student>() {
                new Student() {Num=1, Name="José Carioca", Class="A"},
                 new Student() {Num=2, Name="Scrooge McDuck", Class="B"},
                  new Student() {Num=3, Name="Donald Duck", Class="A"},
                   new Student() {Num=4, Name="Daisy Duck", Class="B"},
                    new Student() {Num=5, Name="Minnie", Class="A"},
                     new Student() {Num=6, Name="Mickey", Class="A"},
            };

            grades = new List<Grade>()
            {
                new Grade() {Num=1,Subject="Math",Nivel=12},
                new Grade() {Num=1,Subject="English",Nivel=10},
                new Grade() {Num=1,Subject="Prog",Nivel=19},
                new Grade() {Num=2,Subject="Math",Nivel=11},
                new Grade() {Num=2,Subject="English",Nivel=8},
                new Grade() {Num=3,Subject="Math",Nivel=9},
                new Grade() {Num=4,Subject="Math",Nivel=11},
                new Grade() {Num=5,Subject="Math",Nivel=15},
                new Grade() {Num=6,Subject="Math",Nivel=6}
            };
        }
    }
}
