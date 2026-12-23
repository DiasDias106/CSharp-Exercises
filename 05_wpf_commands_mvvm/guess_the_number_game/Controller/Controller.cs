using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace guess_the_number.images
{
    internal class Controller :UIElement
    {
        public Cmd cmdGuess { get; set; }
        public Cmd cmdClear { get; set; }


        public Controller()
        {
            cmdGuess = new Cmd(Guess, CanGuess);
            cmdClear = new Cmd(Clear, CanClear);
        }
        MainWindow main = (MainWindow)App.Current.MainWindow;

        public bool CanGuess(object parameter)
        {
            return true;
        }
        public void Guess(object parameter)
        {
            Random random = new Random( );
            string param = parameter.ToString();
            int secret = random.Next(0, 1001);
            int number = Convert.ToInt32(param);
            int temp = 10;
            while (temp != 0) {
                if (number != secret)
                {
                    main.txtresult.Text = "Wrong";
                    temp = temp - 1;
                } else
                {
                    main.txtresult.Text = "correct" + "," + "congratulations\t" + secret;
                }
            }
        }
        public bool CanClear(object parameter)
        {
            return true;
        }
        public void Clear(object parameter)
        {
            main.txtDisplay.Clear();
            main.txtresult.Clear();
        }


    }

}
