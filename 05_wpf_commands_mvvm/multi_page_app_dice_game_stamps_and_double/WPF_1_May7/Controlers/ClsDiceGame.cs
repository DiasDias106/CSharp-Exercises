using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WPF_1_May7.Controlers
{
    public class ClsDiceGame:UIElement
    {


        public int Balance
        {
            get { return (int)GetValue(BalanceProperty); }
            set { SetValue(BalanceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Balance.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BalanceProperty =
            DependencyProperty.Register("Balance", typeof(int), typeof(ClsDiceGame), new PropertyMetadata(1000));



        public int Die1
        {
            get { return (int)GetValue(Die1Property); }
            set { SetValue(Die1Property, value); }
        }

        // Using a DependencyProperty as the backing store for Die1.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty Die1Property =
            DependencyProperty.Register("Die1", typeof(int), typeof(ClsDiceGame), new PropertyMetadata(4));



        public int Die2
        {
            get { return (int)GetValue(Die2Property); }
            set { SetValue(Die2Property, value); }
        }

        // Using a DependencyProperty as the backing store for Die2.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty Die2Property =
            DependencyProperty.Register("Die2", typeof(int), typeof(ClsDiceGame), new PropertyMetadata(6));


        public void roll(int bet)
        {
            if (Balance >= bet) { Balance -= bet; }
            else if (Balance > 0) { bet = Balance; Balance = 0; }
            else { bet = 0; }

            if (bet > 0)
            {
                Random r = new Random();
                Die1 = r.Next(1, 7);
                Die2 = r.Next(1, 7);
                if (Die1 == Die2) RaiseOnPrize(bet);
            }
        }

        //Create the event

        private static readonly RoutedEvent OnPrizeEvent = EventManager.RegisterRoutedEvent(
           "OnPrize",
           RoutingStrategy.Direct,
           typeof(RoutedEventHandler),
           typeof(ClsDiceGame)
          );

        public event RoutedEventHandler OnPrize
        {
            add { AddHandler(OnPrizeEvent, value); }
            remove { RemoveHandler(OnPrizeEvent, value); }
        }

        public class OnPrizeRoutedEventArgs : RoutedEventArgs
        {
            public int Bet;

            public OnPrizeRoutedEventArgs(int bet) : base(OnPrizeEvent)
            {
                Bet = bet;
            }
        }

        public void RaiseOnPrize(int bet)
        {
            OnPrizeRoutedEventArgs args = new OnPrizeRoutedEventArgs(bet);
            RaiseEvent(args);
        }




    }
}
