using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class SubscriptionsViewModel : TabViewModel
    {
        private readonly ISubscriptionService api;

        public SubscriptionsViewModel(ISubscriptionService api)
        {
            this.api = api;
        }

        public List<Option> Options { get; private set; }
        public Option PickedOption { get; set; }
        public string OptionName { get; set; }
        public string OptionCode { get; set; }
        public string OptionPrice { get; set; } = "0";
        public bool Available { get; set; } = true;
        private long editingOption;
        private Guid optionKey = Guid.NewGuid();
        public bool IsNewOption { get { return editingOption == 0; } }

        internal void Load()
        {
            Options = api.Options();
            Notify();
        }

        internal bool Connected(string code)
        {
            return Options != null && Options.Any(x => x.Code == code && x.Connected);
        }

        internal void ResetInput() { optionKey = Guid.NewGuid(); }

        private void ClearOption()
        {
            editingOption = 0; OptionName = OptionCode = ""; OptionPrice = "0"; Available = true;
        }
        public ICommand NewOption { get { return Cmd(ClearOption); } }
        public ICommand EditOption
        {
            get
            {
                return Cmd(() =>
                {
                    var x = PickedOption;
                    Need(x != null, "Выберите услугу.");
                    editingOption = x.Id; OptionCode = x.Code; OptionName = x.Name;
                    OptionPrice = x.Price.ToString(); Available = x.Active;
                });
            }
        }
        public ICommand SaveOption
        {
            get
            {
                return Cmd(() =>
                {
                    api.SaveOption(editingOption, OptionCode, OptionName, OptionPrice, Available);
                    ClearOption(); Saved("Услуга сохранена.");
                });
            }
        }

        private void Switch(bool connect)
        {
            var x = PickedOption;
            Need(x != null, "Выберите услугу.");
            if (!Confirm((connect ? "Подключить за " + x.Price.ToString("N2") + " ₽" : "Отключить бесплатно") +
                " услугу «" + x.Name + "»?")) return;
            api.SwitchOption(optionKey, x.Id, connect, x.Fee);
            optionKey = Guid.NewGuid();
            Saved(connect ? "Услуга подключена." : "Услуга отключена.");
        }

        public ICommand Connect { get { return Cmd(() => Switch(true)); } }
        public ICommand Disconnect { get { return Cmd(() => Switch(false)); } }
    }
}
