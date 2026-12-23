using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Calculator
{
    internal class Exec:ICommand
    {
        private Action<Object> action { get; set; }
        private Predicate<Object> predicado { get; set; }


        public Exec(Action<object> callback, Predicate<Object> pred) {
            this.action = callback;
            this.predicado = pred;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return predicado(parameter);
        }

        public void Execute(object parameter)
        {
            action.Invoke(parameter);
        }
    }
}
