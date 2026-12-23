using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Calculator
{
    internal class Controler:UIElement
    {
        MainWindow window = (MainWindow)App.Current.MainWindow;
        public Exec insert_number { get; set; }

        public Controler()
        {
            this.insert_number = new Exec(insert, canInsert);
        }
        public bool canInsert(Object sender)
        {
            return true;
        }
        public void insert(Object sender)
        {
            window.txtInput.Text = "1";
        }
        
    }
}
