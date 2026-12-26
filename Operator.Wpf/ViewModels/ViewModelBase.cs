using System;
using System.ComponentModel;

namespace Operator.Wpf.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void Notify(string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        protected static string Error(Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.GetType().Name);
            if (ex is InvalidOperationException || ex is ArgumentException) return ex.Message;
            if (ex is OverflowException) return "Слишком большое число.";
            return "Операция не выполнена. Проверьте данные и соединение.";
        }

        protected static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
