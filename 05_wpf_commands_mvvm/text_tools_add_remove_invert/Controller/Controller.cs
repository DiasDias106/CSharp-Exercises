using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1
{
    internal class Controller :UIElement
    {
        public Cmd cmdadd { get; set; }
        public Cmd cmdremove { get; set; }
        public Cmd cmdinvert { get; set; }
        public Cmd cmdExit { get; set; }

        public Controller() {
            cmdadd = new Cmd(Add, CanAdd);
            cmdremove = new Cmd(Remove, CanRemove);
            cmdinvert = new Cmd(Invert, CanInvert);
            cmdExit = new Cmd(Exit, CanExit);
        }
        MainWindow main = (MainWindow)App.Current.MainWindow;
        public bool CanAdd(object parameter)
        {
            return true;
        }
        public void Add(object parameter)
        {
            string param = parameter.ToString();
            main.txtresult.Text = main.txtName.ToString() + "" + main.txtAppend.ToString();
        }
        public bool CanRemove(object parameter)
        {
            return true;
        }
        public void Remove(object parameter)
        {
            string param = parameter.ToString();
            main.txtresult.Text = "";
            main.txtName.Text = "";
            main.txtAppend.Text = "";
        }
        public bool CanInvert(object parameter)
        {
            return true;
        }
        public void Invert(object parameter)
        {
            string param = parameter.ToString();
            main.txtresult.Text = main.txtAppend.ToString()  + "" + main.txtName.ToString();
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
