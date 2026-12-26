using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Operator.Wpf.Commands
{
    public sealed class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> execute;
        private readonly Action<Exception> onError;
        private bool running;
        public event EventHandler CanExecuteChanged;

        public AsyncRelayCommand(Func<Task> execute, Action<Exception> onError)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.onError = onError ?? throw new ArgumentNullException(nameof(onError));
        }

        public bool CanExecute(object parameter) { return !running; }

        public async Task ExecuteAsync()
        {
            if (running) return;
            running = true;
            try
            {
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
                await execute();
            }
            catch (Exception ex) { onError(ex); }
            finally
            {
                running = false;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public async void Execute(object parameter) { await ExecuteAsync(); }
    }
}
