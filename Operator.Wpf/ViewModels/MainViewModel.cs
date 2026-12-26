using Operator.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;
using Operator.Wpf.Commands;

namespace Operator.Wpf.ViewModels
{
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly ITariffService tariffs;
        private readonly IDirectoryService directory;
        private readonly IIdentityService identity;
        public TariffsViewModel Tariffs { get; }
        public ClientsViewModel Clients { get; }
        public AccountViewModel Account { get; }
        public TariffBuilderViewModel Builder { get; }
        public CallsViewModel Calls { get; }
        public SubscriptionsViewModel Subscriptions { get; }
        public ReportViewModel Report { get; }

        public bool Admin { get { return identity.Admin; } }
        public bool IsClient { get { return !Admin; } }
        public string Heading { get { return (Admin ? "Администратор · " : "Клиент · ") + identity.Login; } }
        public string Live { get; private set; } = "";
        public string Message { get; private set; } = "";
        public ICommand Refresh { get; }
        public ICommand Logout { get; }

        public MainViewModel(ITariffService tariffs, IDirectoryService directory, IIdentityService identity,
            WorkspaceTabs tabs, IWindowActions actions)
        {
            this.tariffs = tariffs;
            this.directory = directory;
            this.identity = identity;
            Tariffs = tabs.Tariffs;
            Clients = tabs.Clients;
            Account = tabs.Account;
            Builder = tabs.Builder;
            Calls = tabs.Calls;
            Subscriptions = tabs.Subscriptions;
            Report = tabs.Report;
            foreach (var tab in new TabViewModel[] { Tariffs, Clients, Account, Builder, Calls, Subscriptions, Report })
            {
                tab.Admin = Admin;
                tab.Confirm = actions.Confirm;
                tab.Saved = Saved;
                tab.Status = Status;
            }
            Refresh = new RelayCommand(RefreshData);
            Logout = new RelayCommand(actions.SignOut);
            try { Reload(); }
            catch (Exception ex) { Status(Error(ex)); }
        }

        private void Status(string text)
        {
            Message = text;
            Notify(nameof(Message));
        }

        private void Reload()
        {
            Builder.Load(null);
            Report.Invalidate();
            var plans = tariffs.List().ToList();
            var clients = Admin ? directory.Clients() : new List<Client>();
            var customPlans = tariffs.ListCustom();
            Tariffs.Load(customPlans.Concat(plans).ToList());
            Clients.Load(plans, clients);
            Calls.Load(clients);
            Report.Load(clients);
            Subscriptions.Load();
            Live = "";
            if (IsClient)
            {
                Account.Load(plans, Subscriptions.Connected("SMS"));
                Builder.Load(Account.Card);
                if (Subscriptions.Connected("LIVE"))
                    Live = "Текущий баланс · " + Account.Card.Rubles.ToString("N2") + " ₽";
            }
            Notify(nameof(Live));
        }

        private void Saved(string text)
        {
            try { Reload(); Status(text); }
            catch (Exception ex) { Status(text + " Обновление не удалось. " + Error(ex)); }
        }

        private void RefreshData()
        {
            try
            {
                Reload();
                Account.ResetInput();
                Builder.ResetKey();
                Calls.ResetInput();
                Subscriptions.ResetInput();
                Status("Данные обновлены.");
            }
            catch (Exception ex) { Status(Error(ex)); }
        }
    }
}
