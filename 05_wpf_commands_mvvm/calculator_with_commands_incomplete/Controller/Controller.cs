using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace calculator1.Controller
{
    internal class Controller :UIElement
    {
        public Cmd cmdExit { get; set; }
        public Cmd cmdDelete { get; set; }

        public Cmd cmdOperands { get; set; }
        public Cmd cmdOperators { get; set; }

        MainWindow main = (MainWindow)App.Current.MainWindow;
        public Controller()
        {
            cmdExit = new Cmd(Exit,CanExit) ;
            cmdOperands = new Cmd(Operands, CanOperands);
            cmdOperators = new Cmd(Operators, CanOperators);
        }
        public bool CanExit(object parameter)
        {
            return true;
        }
        public void Exit(object parameter)
        {
            App.Current.Shutdown();
        }
        
        public bool CanOperands(object parameter)
        {
            return true;
        }
        public void Operands(object parameter)
        {
            string target = parameter.ToString();
            switch (target)
            {
                case "1":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "1";
                    break;
                case "2":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "2";
                    break;
                case "3":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "3";
                    break;
                case "4":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "4";
                    break;
                case "5":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "5";
                    break;
                case "6":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "6";
                    break;
                case "7":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "7";
                    break;
                case "8":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "8";
                    break;
                case "9":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "9";
                    break;
                case "0":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "0";
                    break;
                case "ca":
                    main.txtInput.Text = "";
                    main.txtDisplay.Text = "";
                    break;
                case ",":
                    main.txtInput.Text = main.txtInput.Text + ",";
                    break;
            }
        }
        public bool CanOperators(object parameter)
        {
            return true;
        }
        public void Operators(object parameter)
        {
            string target = parameter.ToString();
            switch (target)
            {
                case "+":


            }
        }
    }

}
