using Operator.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class ClientsViewModel : TabViewModel
    {
        private readonly IDirectoryService api;

        public ClientsViewModel(IDirectoryService api, IIdentityService identity, IWindowActions actions)
        {
            this.api = api;
            this.identity = identity;
            this.actions = actions;
        }

        private readonly IIdentityService identity;
        private List<TariffDto> Plans { get; set; }
        private List<Client> Clients { get; set; } = new List<Client>();
        private readonly IWindowActions actions;
        public string Search { get; set; }
        public List<Client> Found { get; private set; }

        internal void Load(List<TariffDto> plans, List<Client> clients)
        {
            Plans = plans;
            Clients = clients;
            Filter();
            Notify();
        }

        private void Filter()
        {
            string key = (Search ?? "").Trim();
            Found = Clients.Where(x => x.Label.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }
        public ICommand FindClient { get { return Cmd(Filter); } }

        public Client PickedClient { get; set; }
        private long editingClient;
        private long originalPlan;
        public string ClientTitle { get { return editingClient == 0 ? "Новый клиент" : "Изменение клиента № " + editingClient; } }
        public string ClientName { get; set; }
        public string Phone { get; set; }
        private bool company;
        public bool Company
        {
            get { return company; }
            set
            {
                if (company == value) return;
                company = value; InitialPlan = null; Notify(nameof(InitialPlans));
            }
        }
        public List<TariffDto> InitialPlans
        {
            get { return (Plans ?? new List<TariffDto>()).Where(t => t.Corporate == Company).ToList(); }
        }
        public bool Enabled { get; set; } = true;
        public TariffDto InitialPlan { get; set; }
        public bool AddingClient { get { return editingClient == 0; } }

        private void ResetClient()
        {
            editingClient = 0; ClientName = Phone = "";
            Company = false; Enabled = true; InitialPlan = null;
        }
        public ICommand NewClient { get { return Cmd(ResetClient); } }
        public ICommand EditClient
        {
            get
            {
                return Cmd(() =>
                {
                    var c = PickedClient;
                    Need(c != null, "Выберите строку клиента.");
                    editingClient = c.Id; ClientName = c.Name; Phone = c.Phone; Company = c.Company;
                    Enabled = c.Active; originalPlan = c.TariffId;
                    InitialPlan = Plans.FirstOrDefault(t => t.Id == originalPlan);
                });
            }
        }
        public ICommand SaveClient
        {
            get
            {
                return Cmd(() =>
                {
                    api.SaveClient(new Client
                    {
                        Id = editingClient,
                        Name = ClientName,
                        Phone = Phone,
                        Company = Company,
                        Active = Enabled,
                        TariffId = AddingClient ? (InitialPlan?.Id ?? 0L) : originalPlan
                    });
                    ResetClient();
                    Saved("Клиент сохранён.");
                });
            }
        }

        public ICommand AddLogin
        {
            get
            {
                return Cmd(() =>
                {
                    var client = PickedClient;
                    Need(client != null, "Выберите клиента в таблице.");
                    if (actions.AskLogin(client.Label, (login, password) => identity.RegisterClient(client.Id, login, password)))
                        Status("Учётная запись создана.");
                });
            }
        }
    }
}
