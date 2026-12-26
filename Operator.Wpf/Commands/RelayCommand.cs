using System;
using System.Windows.Input;

namespace Operator.Wpf.Commands
{
    public sealed class RelayCommand : ICommand
    {
        private readonly Action run;

        public RelayCommand(Action run)
        {
            this.run = run;
        }

        public event EventHandler CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object parameter) { return true; }
        public void Execute(object parameter) { run(); }
    }
}
