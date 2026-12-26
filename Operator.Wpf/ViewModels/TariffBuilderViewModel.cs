using System;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class TariffBuilderViewModel : TabViewModel
    {
        private readonly ITariffBuilderService api;
        private Client client;
        private TariffQuote quote;
        private Guid key = Guid.NewGuid();
        private int blocks = 20;
        private int city = 4;
        private int intercity = 4;
        private int international = 3;
        private string planName = "";

        public string PlanName
        {
            get { return planName; }
            set { if (planName == value) return; planName = value; Notify(nameof(PlanName)); Notify(nameof(PreviewName));  Notify(nameof(CanActivate)); Notify(nameof(Result)); }
        }

        public TariffBuilderViewModel(ITariffBuilderService api)
        {
            this.api = api;
            Recalculate();
        }

        internal void Load(Client card)
        {
            client = card;
            Notify();
        }

        internal void ResetKey() { key = Guid.NewGuid(); }

        public int Blocks { get { return blocks; } set { Set(ref blocks, value, 100); } }
        public int City { get { return city; } set { Set(ref city, value, 8); } }
        public int Intercity { get { return intercity; } set { Set(ref intercity, value, 8); } }
        public int International { get { return international; } set { Set(ref international, value, 5); } }

        private void Set(ref int field, int value, int max)
        {
            if (value == field || value < 0 || value > max) return;
            field = value;
            Recalculate();
        }

        private void Recalculate()
        {
            quote = api.Quote(blocks * 512, 50 + city * 25, 100 + intercity * 50, 500 + international * 500);
            Notify();
        }

        private static string Money(long cents) { return (cents / 100m).ToString("N2") + " ₽"; }
        public string Package { get { return string.Format("{0:N0} МБ ({1:0.#} ГБ)", quote.InternetMb, blocks / 2m); } }
        public string CityRate { get { return Money(quote.Local) + "/мин"; } }
        public string IntercityRate { get { return Money(quote.Intercity) + "/мин"; } }
        public string InternationalRate { get { return Money(quote.International) + "/мин"; } }
        public string BaseCost { get { return Money(quote.BaseFee); } }
        public string InternetCost { get { return Money(quote.InternetFee); } }
        public string CityCost { get { return Money(quote.LocalFee); } }
        public string IntercityCost { get { return Money(quote.IntercityFee); } }
        public string InternationalCost { get { return Money(quote.InternationalFee); } }
        public string Price { get { return Money(quote.Total); } }
        public string PreviewName { get { return string.IsNullOrWhiteSpace(PlanName) ? "Ваш тариф" : PlanName.Trim(); } }
        public string Example
        {
            get
            {
                return string.Format("40 минут по городу: {0}. Вместе с переходом: {1}.",
                    Money(40L * quote.Local), Money(quote.Total + 40L * quote.Local));
            }
        }
        public string Balance { get { return client == null ? "—" : Money(client.Balance); } }
        public string Category
        {
            get { return client == null ? "" : (client.Company ? "Корпоративный тариф" : "Тариф для физического лица"); }
        }

        public string Current
        {
            get
            {
                if (client == null) return "Обновите данные абонента.";
                return string.Format("Сейчас: {0}. Пакет {1:N0} МБ. Минута по городу {2}, межгород {3}, за рубеж {4}.",
                    client.Plan, client.InternetMb, Money(client.Local), Money(client.Intercity), Money(client.International));
            }
        }

        private bool Same
        {
            get
            {
                return client != null && client.InternetMb == quote.InternetMb && client.Local == quote.Local &&
                    client.Intercity == quote.Intercity && client.International == quote.International;
            }
        }
        public bool CanActivate { get { return client != null && !string.IsNullOrWhiteSpace(PlanName) && !Same && client.Balance >= quote.Total; } }
        public string Result
        {
            get
            {
                if (client == null) return "Нажмите «Обновить».";
                if (string.IsNullOrWhiteSpace(PlanName)) return "Введите название тарифа.";
                if (Same) return "Эти условия уже действуют.";
                decimal left = (client.Balance - (decimal)quote.Total) / 100m;
                return left < 0 ? "Не хватает " + (-left).ToString("N2") + " ₽. Пополните счёт в кабинете."
                    : "Останется " + left.ToString("N2") + " ₽";
            }
        }

        public ICommand Reset
        {
            get { return Cmd(() => { PlanName = ""; blocks = 20; city = 4; intercity = 4; international = 3; Recalculate(); }); }
        }

        public ICommand Activate
        {
            get
            {
                return Cmd(() =>
                {
                    Need(CanActivate, Result);
                    string title = PlanName.Trim();
                    var selected = quote;
                    long oldId = client.TariffId;
                    string msg = "Тариф <<" + title + ">>" + Environment.NewLine + Category + Environment.NewLine + Environment.NewLine + "Интернет: " + Package + Environment.NewLine + "По городу: " + CityRate + Environment.NewLine + "Межгород: " + IntercityRate + Environment.NewLine + "За рубеж: " + InternationalRate + Environment.NewLine + Environment.NewLine + "Списать " + Price + " один раз и сменить тариф?";
                    if (!Confirm(msg)) return;
                    api.Activate(key, oldId, selected, title);
                    ResetKey();
                    PlanName = "";
                    client = null;
                    Saved("Тариф <<" + title + ">> подключён. Списано " + Money(selected.Total) + ".");
                });
            }
        }
    }
}
