using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using WPF_1_May7.Views;

namespace WPF_1_May7.Controlers
{
    public class Controller:UIElement
    {
        public ClsDiceGame myGame { get; set; }

        public Cmd cmdRoll { get; set; }
        public Cmd cmdExit { get; set; }
        public Cmd cmdNavigate { get; set; }

        public Cmd cmdDouble { get; set; }

        public Cmd cmdStamps { get; set; }

        public Controller() {
            myGame = new ClsDiceGame();
            myGame.OnPrize += MyGame_OnPrize;
            cmdRoll = new Cmd(Roll, canRoll);
            cmdExit = new Cmd(Exit,canExit);
            cmdNavigate = new Cmd(Navigate,canNavigate);
            cmdDouble = new Cmd(CalculateDouble,canCalculateDouble);
            cmdStamps = new Cmd(CalculateStamps, canCalculateStamps);

            //With the Library class
            //cmdStamps = new Cmd(TrocaSelos, canTrocaSelos);
        }

        private void MyGame_OnPrize(object sender, RoutedEventArgs e)
        {
            DiceGame page = (DiceGame)main.frame.Content;
            ClsDiceGame game = (ClsDiceGame)sender;
            int prize = game.Die1 * 2 * ((ClsDiceGame.OnPrizeRoutedEventArgs)e).Bet;
            game.Balance += prize;
            StringBuilder sb = new StringBuilder();
            sb.Append("Congratulations, you won \r\n");
            sb.Append($"{prize} euros");
            //page.lblDisplay.Content = "Congratulations, you won "+ prize + "";
            page.lblDisplay.Content = sb.ToString();
            string path = AppDomain.CurrentDomain.BaseDirectory;
            int idx = path.IndexOf("bin");
            path = path.Substring(0, idx) + "dice/gong.wav";
            SoundPlayer soundPlayer = new SoundPlayer(path);
            soundPlayer.Load();
            soundPlayer.Play();

        }

        public bool canRoll(Object parameter)
        {
            if (parameter == null) return false;
            if(int.TryParse(parameter.ToString(), out int bet))
            {
                if(bet > 0) return true;
            }
            return false;
        }
        public void Roll(Object parameter)
        {
            DiceGame page = (DiceGame)main.frame.Content;
            page.lblDisplay.Content = "";
            
            if(int.TryParse(parameter.ToString(), out int bet))
            {
                if(bet == 0) page.lblDisplay.Content = "No bet";
                myGame.roll(bet);
                if (myGame.Balance == 0){

                    page.slider.Value = 0;
                    page.lblDisplay.Content = "Out of money!!!";
                }
            }
            else
            {
                page.lblDisplay.Content = "No bet";
            }
        }




        //Object because it accepts anything 
        public Boolean canCalculateDouble(Object parameter)
        {
            if(string.IsNullOrEmpty(parameter.ToString())) return false;
            if(int.TryParse(parameter.ToString(), out int result) ) return true;
            return false;
        }

        public void CalculateDouble(Object parameter)
        {
            DoubleNumber doublePage = (DoubleNumber)main.frame.Content;
            int i = int.Parse(parameter.ToString());

            doublePage.result.Content = (2 * i).ToString();
        }

        public Boolean canNavigate(Object parameter)
        {
            if(string.IsNullOrEmpty(main.frame.Source.ToString())) return true;
            if(string.IsNullOrEmpty(parameter.ToString())) return false;

            String target = parameter.ToString();
            String current = main.frame.Source.ToString();

            if(current.Contains(target)) return false;

            return true;
        }

        MainWindow main = (MainWindow)App.Current.MainWindow;
        public void Navigate(object parameter)
        {
            string target = parameter.ToString();
            switch(target)
            {
                case "Home":
                    main.frame.Source = new Uri("/Views/Home.xaml", UriKind.Relative);
                    break;

                case "DoubleNumber":
                    main.frame.Source = new Uri("/Views/DoubleNumber.xaml", UriKind.Relative);
                    break;

                case "Stamps":
                    main.frame.Source = new Uri("/Views/Stamps.xaml", UriKind.Relative);
                    break;

                case "DiceGame":
                    main.frame.Source = new Uri("/Views/DiceGame.xaml", UriKind.Relative);
                    break;

                default:
                    main.frame.Source = new Uri("/Views/Home.xaml", UriKind.Relative);
                    break;



            }
        }



        //Stamps using the Library class
        //public bool canTrocaSelos(Object parameter)
        //{
        //    if (parameter == null || String.IsNullOrEmpty(parameter.ToString())) return false;
        //    int euros;
        //    if (int.TryParse(parameter.ToString(), out euros))
        //    {
        //        if (euros > 0) return true;
        //        return false;
        //    }
        //    else return false;

        //}
        //public void TrocaSelos(object parameter)
        //{
        //    int euros;
        //    WPF_1_May7.Views.Stamps pgselos = (Stamps)main.frame.Content;
        //    if(int.TryParse(parameter.ToString(),out euros))
        //    {
        //        pgselos.lblresultado.Content = Library.exchangeStamps(euros);

        //    }
        //    else
        //    {
        //        pgselos.lblresultado.Content = "Invalid amount";
        //    }
        //}

        public bool canCalculateStamps(object parameter)
        {
            if (string.IsNullOrEmpty(parameter.ToString())) return false; //if the box is empty
            if (int.TryParse(parameter.ToString(), out int result)) return true; // if the box has something that is not a number
            else return false;
        }

        public void CalculateStamps(object parameter)
        {
            String path = AppDomain.CurrentDomain.BaseDirectory;
            int idx = path.LastIndexOf("bin");
            path = path.Substring(0, idx) + @"\sounds\screw.wav";
            SoundPlayer player = new SoundPlayer(path);

            player.Load();
            player.Play();

            Stamps stamps = (Stamps)main.frame.Content;
            int i = int.Parse(parameter.ToString());
            int quot, r;
            int[] answer = new int[2] { 0, 0 };
            if (i > 8)
            {
                quot = i / 8;
                r = i % 8;
                switch (r)
                {
                    case 0:
                        answer[0] = quot; answer[1] = quot;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 1:
                        answer[0] = quot + 2; answer[1] = quot - 1;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 2:
                        answer[0] = quot - 1; answer[1] = quot + 1;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 3:
                        answer[0] = quot + 1; answer[1] = quot;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 4:
                        answer[0] = quot + 3; answer[1] = quot - 1;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 5:
                        answer[0] = quot; answer[1] = quot + 1;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 6:
                        answer[0] = quot + 2; answer[1] = quot;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                    case 7:
                        answer[0] = quot - 1; answer[1] = quot + 2;
                        stamps.result.Content = "3-cent stamps:" + answer[0].ToString() + "\t" + "5-cent stamps:" + answer[1].ToString();
                        break;
                }
            }
            else
            {
                if (i == 3) { answer[0] = 1; answer[1] = 0; stamps.result.Content = answer[0].ToString() + "\t" + answer[1].ToString(); }
                else if (i == 5) { answer[0] = 0; answer[1] = 1; stamps.result.Content = answer[0].ToString() + "\t" + answer[1].ToString(); }
                else if (i == 6) { answer[0] = 2; answer[1] = 0; stamps.result.Content = answer[0].ToString() + "\t" + answer[1].ToString(); }
                else { stamps.result.Content = "amount returned:" + i; }
            }
        }

        public Boolean canExit(Object parameter)
        {
            return true;
        }

        public void Exit(Object parameter)
        {
            App.Current.Shutdown();
        }
    }
}
