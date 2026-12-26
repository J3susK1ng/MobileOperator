using System;
using System.Windows;
using System.Windows.Controls;

namespace Operator.Wpf.Views.Dialogs
{
    public sealed class CredentialsDialog : Window
    {
        private readonly TextBox login = new TextBox { MaxLength = 64 };
        private readonly PasswordBox password = new PasswordBox { MaxLength = 128 };

        public CredentialsDialog(string title, string button, bool creating)
        {
            Title = title;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            SizeToContent = SizeToContent.Height;
            Width = 420;
            ResizeMode = ResizeMode.NoResize;
            var form = new StackPanel { Margin = new Thickness(24) };
            form.Children.Add(new TextBlock { Text = title, FontSize = 18, TextWrapping = TextWrapping.Wrap });
            form.Children.Add(new Label { Content = "Логин" });
            form.Children.Add(login);
            form.Children.Add(new Label { Content = creating ? "Пароль (10–128 символов)" : "Пароль" });
            form.Children.Add(password);
            var ok = new Button { IsDefault = true, Content = button, Margin = new Thickness(0, 16, 0, 4) };
            ok.Click += (s, e) => DialogResult = true;
            form.Children.Add(ok);
            form.Children.Add(new Button { IsCancel = true, Content = "Отмена" });
            Content = form;
            Loaded += (s, e) => login.Focus();
        }

        public bool Request(Action<string, string> use)
        {
            try
            {
                if (ShowDialog() != true) return false;
                use(login.Text, password.Password);
                return true;
            }
            finally { password.Clear(); }
        }
    }
}
