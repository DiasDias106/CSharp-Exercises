using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq_exercises
{
    internal class Program
    {
        static List<Student> students = new List<Student>()
        {
            new Student { Num = 1, Name = "Scrooge McDuck", Class = "A" },
            new Student { Num = 2, Name = "Donald Duck", Class = "B" },
            new Student { Num = 3, Name = "Grandma Duck", Class = "A" },
            new Student { Num = 4, Name = "Fethry Duck", Class = "B" },
            new Student { Num = 5, Name = "José Carioca", Class = "A" }
        };

        private static List<Exam> exams = new List<Exam>()
        {
            new Exam { Num = 1, Subject = "ProgII", Grade = 12 },
            new Exam { Num = 1, Subject = "DB", Grade = 9 },
            new Exam { Num = 1, Subject = "Networks", Grade = 11 },
            new Exam { Num = 2, Subject = "ProgII", Grade = 12 },
            new Exam { Num = 2, Subject = "DB", Grade = 16 },
            new Exam { Num = 2, Subject = "Networks", Grade = 17 },

            new Exam { Num = 3, Subject = "DB", Grade = 10 },
            new Exam { Num = 3, Subject = "Networks", Grade = 11 },
            new Exam { Num = 4, Subject = "ProgII", Grade = 9 },
            new Exam { Num = 4, Subject = "Networks", Grade = 15 },
        };

        static void Main(string[] args)
        {
            //Students in class A
            //var subjects = exams.Select(e => e.Subject).Distinct()
            //    .Where(z=>z.Contains("r"))
            //    .OrderBy(d => d);
            //foreach(var d in subjects) Console.WriteLine($"{d}");
            var delta = students.Join(
                exams,
                a => a.Num,
                e => e.Num,
                (al, ex) => new
                {
                    Num = al.Num,
                    Name = al.Name,
                    Class = al.Class,
                    Subject = ex.Subject,
                    Grade = ex.Grade

                }
            ).GroupBy(
                x => x.Class,
                x => x,
                (k, g) => new {
                    Class = k,
                    Average = g.Average(x => x.Grade),
                    TotalExams = g.Count(),
                    Passed = g.Count(x => x.Grade >= 10)
                }
            ).OrderByDescending(e => e.Average);

            foreach (var i in delta) Console.WriteLine($"{i.Class} " +
                                                       $"Average:{i.Average:0.00} TotalExams:{i.TotalExams} Passed:{i.Passed}");
        }
    }
}
