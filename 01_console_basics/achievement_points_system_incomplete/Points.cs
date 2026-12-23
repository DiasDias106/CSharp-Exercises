using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace points_system
{
    internal class Points
    {
        public int Score { get; set; }
        public Points(int npoints) {
            this.Score = npoints;
        }
        public void unlock(int Points)
        {
            if(Score >= 100)
            {
                Console.WriteLine("achievement unlocked");
            }
        }
    }
}
