using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorWPF.Controller
{
    internal class Controller : UIElement
    {
        public Exec exenum { get; set; }

        public Controller()
        {
            this.exenum = new Exec(Execnum, canExecnum);
        }

        MainWindow main = (MainWindow)App.Current.MainWindow;

        public void Execnum(Object parameter)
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
                default:
                    break;
            }
        }

        public bool canExecnum(object obj)
        {
            return true;
        }


    }
}
