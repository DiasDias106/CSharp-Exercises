using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General_practice
{
    internal class Data
    {
        #region overload
        //string[] Name = new string[5];
        //int[] number = new int[5];
        //int[] grade = new int[5];

        //public Data(string[] pname, int[] pnumber)
        //{
        //    for(int i = 0; i < 5; i++)
        //    {
        //        this.Name[i] = pname[i];
        //        this.number[i] = pnumber[i];
        //    }
        //}
        //public Data(string[] pname, int[] pnumber, int[] grade) : this(pname, pnumber)
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        this.grade[i] = grade[i];
        //    }
        //}
        #endregion
        #region override
        public override string ToString()
        {
            return $" Overridden ToString()";
        }

        public virtual void show()
        {
            Console.WriteLine(ToString());
        }





        #endregion
    }
}
