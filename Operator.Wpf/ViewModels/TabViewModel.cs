using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Operator.Wpf.Commands;

namespace Operator.Wpf.ViewModels
{
    public abstract class TabViewModel : ViewModelBase
    {
        public bool Admin { get; internal set; }
        public bool IsClient { get { return !Admin; } }
        internal Func<string, bool> Confirm { get; set; } = text => false;
        internal Action<string> Saved { get; set; } = text => { };
        internal Action<string> Status { get; set; } = text => { };

        private readonly Dictionary<string, ICommand> commands = new Dictionary<string, ICommand>();

        protected ICommand Cmd(Action action, [CallerMemberName] string property = "")
        {
            ICommand command;
            if (commands.TryGetValue(property, out command)) return command;
            command = new RelayCommand(() =>
            {
                try { Status(""); action(); }
                catch (Exception ex) { Status(Error(ex)); }
                Notify();
            });
            commands.Add(property, command);
            return command;
        }
    }
}
