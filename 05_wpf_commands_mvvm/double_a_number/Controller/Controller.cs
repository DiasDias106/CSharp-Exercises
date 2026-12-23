using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DoubleNumber.Controller
{
    internal class Controller:UIElement
    {
        public Exec execExit { get; set; }
        public Controller()
        {
            this.execExit = new Exec(Exit, CanExit);
        }
        public bool CanExit(object parameter)
        {
            return true;
        }
        public void Exit(object parameter)
        {
            App.Current.Shutdown();   
        }
    }
}
