using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private event Action _execute;
        private event Func<bool> _canExecute;

        public void Execute(object parametr)
        {
            _execute();
        }

        public void CheckCanExecute()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
        public bool CanExecute(object parametr)
        {
            return _canExecute == null ? true : _canExecute();
        }

        public RelayCommand(Action Execute, Func<bool> CanExecute)
        {
            _execute = Execute;
            _canExecute = CanExecute;
        }
        public RelayCommand(Action Execute)
        {
            _execute = Execute;
        }
    }
}
