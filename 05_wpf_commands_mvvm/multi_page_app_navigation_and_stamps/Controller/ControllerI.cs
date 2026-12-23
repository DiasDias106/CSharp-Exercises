using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Wpf1.Controller
{
    internal class ControllerI : UIElement
    {
        public Cmd cmdExit { get; set; }
        public Cmd cmdNavigate { get; set; }
        public ControllerI()
        {
            cmdExit = new Cmd(Exit, canExit);
            cmdNavigate=new Cmd(Navigate, canNavigate);
        }

        MainWindow main = (MainWindow)App.Current.MainWindow;

        public bool canNavigate(Object parameter)
        {
            return true;
        }
        public void Navigate(Object parameter)
        {
            string target = parameter.ToString();
            switch (target)
            {
                case "Dice":
                    main.frame.Source = new Uri("/View/Dice.xaml", UriKind.Relative);
                    break;
                case "Home":
                    main.frame.Source = new Uri("/View/Home.xaml",UriKind.Relative);
                    break;
                case "Stamps":
                    main.frame.Source = new Uri("/View/Stamps.xaml",UriKind.Relative);
                    break;

                default:
                    main.frame.Source = new Uri("/View/Home.xaml", UriKind.Relative);
                    break;
            }

        }


        public bool canExit(Object paramter)
        {
            return true;
        }
        public void Exit(Object parameter)
        {
            App.Current.Shutdown();
        }

    }
}
