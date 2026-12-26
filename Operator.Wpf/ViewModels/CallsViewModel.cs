using System;
using System.Collections.Generic;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class CallsViewModel : TabViewModel
    {
        private readonly ICallService api;

        public CallsViewModel(ICallService api)
        {
            this.api = api;
        }

        public List<Client> Clients { get; private set; }

        internal void Load(List<Client> clients)
        {
            Clients = clients;
            Caller = null;
            Notify();
        }

        internal void ResetInput()
        {
            callKey = Guid.NewGuid();
            Target = Minutes = "";
            Notify();
        }

        public Client Caller { get; set; }
        public string Target { get; set; }
        public string Minutes { get; set; }
        public int Category { get; set; }
        private Guid callKey = Guid.NewGuid();

        public ICommand Finish
        {
            get
            {
                return Cmd(() =>
                {
                    Need(Caller != null, "Выберите звонящего.");
                    if (!Confirm("Зарегистрировать звонок от " + Caller.Phone + " на " + Target +
                        " длительностью " + Minutes + " мин и списать стоимость?")) return;
                    decimal paid = api.FinishCall(callKey, Caller.Id, Target, Minutes, Category);
                    callKey = Guid.NewGuid();
                    Minutes = Target = "";
                    Saved("Разговор сохранён. Списано " + paid.ToString("N2") + " ₽.");
                });
            }
        }
    }
}
