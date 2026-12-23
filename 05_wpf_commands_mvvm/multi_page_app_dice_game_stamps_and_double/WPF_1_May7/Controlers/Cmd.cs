using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WPF_1_May7.Controlers
{
    //the command is what makes the connection
    public class Cmd : ICommand
    {
        //delegate: method pointer

        private Action<object> _execute;
        private Predicate<object> _canExecute;

        public Cmd(Action<object> execute, Predicate<object> canExecute)
        {
            this._execute = execute;   //this refers to the future object
            this._canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute.Invoke(parameter);
        }

        public void Execute(object parameter)
        {
            _execute.Invoke(parameter);
        }
    }
}
