using System;

namespace Operator.Wpf.Services
{
    public interface IWindowActions
    {
        bool ReopenLogin { get; }
        bool Confirm(string message);
        bool AskLogin(string title, Action<string, string> submit);
        void SignOut();
    }
}
