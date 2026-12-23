using Linq_report;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq_report
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DB db = new DB();
            db.students.Add(new Student() { Num=100,Name="Goofy", Class="B"});
            Student removed = db.students.Where(x=>x.Name.Equals("José Carioca")).FirstOrDefault(); 
            if(removed!=null)db.students.Remove(removed);

            removed = db.students.Find(x=>x.Num==100);
            if (removed != null) db.students.Remove(removed);
            var alpha = from a in db.students
                       orderby a.Name descending
                       //where a.Class.Equals("A")
                       select a;

            Student edited = db.students.Find(x => x.Name.Equals("Daisy Duck"));
            if (edited != null) edited.Name = "Daisy Duck, Donald's girlfriend";
            foreach (var a in alpha) Console.WriteLine($"{a.ToString(),44}");

            Console.WriteLine("\n\n\n--------------------(Totals)---------------------");
            var bravo = from a in db.students
                        group a by a.Class
                        into G
                        select new { Class = G.Key, Total = G.Count(), Students = G };

            foreach(var b in bravo)
            {
                Console.WriteLine($"\t\t::::::::::::::::::::::::::: CLASS:{String.Format("{0,-2}",b.Class)} Total students {b.Total}");
                foreach(var a in b.Students) Console.WriteLine($"{a.ToString(),33}");
            }
            Console.WriteLine("--------------------(Statistics)---------------------");

            //Show each student's name, number of grades, average grade, number of fails,
            //                   highest and lowest grade, and below this line
            //                   of statistics per student, show the list of their
            //                   subjects and levels. 
            var charlie = from a in db.students
                          join n in db.grades
                          on a.Num equals n.Num
                          let item = new { Num = a.Num, Name = a.Name, Subject = n.Subject, Nivel = n.Nivel }
                          group item by item.Name
                          into G
                          select new {Name=G.Key, Total=G.Count(), Average=G.Average(x=>x.Nivel).ToString("00.00"), 
                                       Fails=G.Count(x=>x.Nivel<10), Max=G.Max(x=>x.Nivel) , Min = G.Min(x=>x.Nivel), 
                              Grades=G };

            foreach(var c in charlie)
            {
                Console.WriteLine($"Name:{String.Format("{0,-24}",c.Name)}\t Total:{c.Total}\t" +
                    $" Average:{c.Average} Fails:{c.Fails}  Max:{c.Max} Min:{c.Min}   ");

                foreach(var s in c.Grades) Console.WriteLine($"\n {s.Subject}::{s.Nivel}");
                Console.WriteLine("\n---------------------------------------------------------------------\n");
            }



            Console.ReadLine();
        }
    }
}


//var charlie = from a in db.students
//              join n in db.grades
//              on a.Num equals n.Num
//              let item = new { Num = a.Num, Name = a.Name, Class = a.Class, Subject = n.Subject, Nivel = n.Nivel }
//              group item by item.Name
//                         into G
//              select new { Name = G.Key, Total = G.Count(), Fails = G.Count(x => x.Nivel < 10), Average = G.Average(x => x.Nivel), Data = G };

//foreach (var c in charlie)
//{
//    Console.WriteLine($"{c.Name} Average:{c.Average.ToString("00.00")} Count:{c.Total}  Fails:{c.Fails}");
//    foreach (var d in c.Data) Console.WriteLine($"{d.Subject}->{d.Nivel}");
//    Console.WriteLine("\n-------------------------------------------------------\n");

//}