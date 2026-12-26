using System;
using System.Windows;
using Operator.Wpf.Views;
using Operator.Wpf.Views.Dialogs;

namespace Operator.Wpf.Services
{
    internal sealed class WindowActions : IWindowActions
    {
        private readonly MainWindow window;
        public bool ReopenLogin { get; private set; }

        public WindowActions(MainWindow window) { this.window = window; }

        public bool Confirm(string message)
        {
            return MessageBox.Show(window, message, "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        }

        public bool AskLogin(string title, Action<string, string> submit)
        {
            return new CredentialsDialog(title, "Создать вход", true) { Owner = window }.Request(submit);
        }

        public void SignOut()
        {
            ReopenLogin = true;
            window.Close();
        }
    }
}
