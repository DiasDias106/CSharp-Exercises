using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Using_threads
{
    internal class ThreadWork
    {
        public static void run1()
        {
            Console.WriteLine("thread 1 started");
            Thread.Sleep(2000);
            Console.WriteLine("thread 1 finished");
        }
        public static void run2(object word)
        {
            Console.WriteLine("thread 2 started");
            Thread.Sleep(1000);
            Console.WriteLine("thread 2 finished");
        }
    }
}
