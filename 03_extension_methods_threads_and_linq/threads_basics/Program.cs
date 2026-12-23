using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
namespace Using_threads
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread thread1 = new Thread(new ThreadStart(ThreadWork.run1));
            thread1.Start();

            Thread thread2 = new Thread(new ParameterizedThreadStart(ThreadWork.run2));
            thread2.Start("thread with parameter");

            thread1.Join();
            thread2.Join();

            Console.WriteLine("the threads finished");
            Console.ReadKey();
        }
    }
}
