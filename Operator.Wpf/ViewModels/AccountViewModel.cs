using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class AccountViewModel : TabViewModel
    {
        private readonly IBillingService api;

        public AccountViewModel(IBillingService api, IBusinessClock clock)
        {
            var today = clock.Today;
            this.api = api;
            MoneyFrom = today.AddMonths(-1);
            MoneyTo = today;
        }

        public Client Card { get; private set; }
        public List<TariffDto> Choices { get; private set; }
        public TariffDto NextPlan { get; set; }
        public string Amount { get; set; }
        public DateTime? MoneyFrom { get; set; }
        public DateTime? MoneyTo { get; set; }
        public List<Payment> Payments { get; private set; }
        public string MoneySummary { get; private set; }
        private Guid topKey = Guid.NewGuid();
        private Guid tariffKey = Guid.NewGuid();
        private bool smsEnabled;

        internal void ResetInput()
        {
            topKey = Guid.NewGuid();
            tariffKey = Guid.NewGuid();
            Amount = "";
            NextPlan = null;
            Notify();
        }

        internal void Load(List<TariffDto> plans, bool sms)
        {
            smsEnabled = sms;
            Card = api.Me();
            Choices = plans.Where(t => t.Corporate == Card.Company).ToList();
            NextPlan = null;
            try { ShowHistory(); }
            catch (Exception ex) { MoneySummary = "История недоступна. " + Error(ex); }
            finally { Notify(); }
        }

        private void ShowHistory()
        {
            Payments = null; MoneySummary = "";
            Need(MoneyFrom.HasValue && MoneyTo.HasValue, "Задайте обе даты истории.");
            Payments = api.History(MoneyFrom.Value, MoneyTo.Value);
            MoneySummary = string.Format("Операций за период: {0}. Изменение баланса: {1:N2} ₽",
                Payments.Count, Payments.Sum(p => p.Rubles));
        }

        public ICommand GetHistory { get { return Cmd(ShowHistory); } }
        public ICommand TopUp
        {
            get
            {
                return Cmd(() =>
                {
                    long sum = api.ParseAmount(Amount);
                    Need(sum > 0, "Введите сумму больше нуля.");
                    if (!Confirm("Пополнить счёт на " + (sum / 100m).ToString("N2") + " ₽?")) return;
                    api.TopUp(topKey, sum);
                    topKey = Guid.NewGuid();
                    Amount = "";
                    string text = "Зачислено " + (sum / 100m).ToString("N2") + " ₽.";
                    if (smsEnabled) text = "Учебный SMS-чек · " + Card.Phone + " · " + text;
                    Saved(text);
                });
            }
        }

        public ICommand ChangePlan
        {
            get
            {
                return Cmd(() =>
                {
                    var t = NextPlan;
                    Need(t != null, "Выберите новый тариф.");
                    Need(t.Id != Card.TariffId, "Данный тариф уже подключен.");
                    if (!Confirm("Подключить «" + t.Name + "» за " + t.Fee.ToString("N2") + " ₽?")) return;
                    api.Change(tariffKey, t.Id, checked((long)(t.Fee * 100m)));
                    tariffKey = Guid.NewGuid();
                    Saved("Подключён тариф «" + t.Name + "».");
                });
            }
        }
    }
}
