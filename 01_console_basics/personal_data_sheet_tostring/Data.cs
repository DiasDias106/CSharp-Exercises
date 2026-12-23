using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personal_data_sheet
{
    internal class Data
    {
        private string name;
        private int number;
        private int age;
        private string profession;

        public string Name { get; set; }
        public int Number
        {
            get { return number; }
            set { if (value > 0 && value <= 100) number = value; }
        }
        public int Age
        {
            get { return age; }
            set { if (value > 0 && value < 110) age = value; }
        }
        public string Profession { get; set; }

        public Data(string pname, int pnumber, int page, string pprofession)
        {
            this.Name = pname;
            this.Number = pnumber;
            this.Age = page;
            this.Profession = pprofession;
        }
        public override string ToString()
        {
            return $" Name: {Name} \t Number: {Number} \t Age: {Age} \t Profession: {Profession}";
        }
        public virtual void show()
        {
            Console.WriteLine("Your data sheet");
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine(ToString());
            Console.WriteLine("End of sheet");
        }
    }
}
