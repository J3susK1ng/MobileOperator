using System;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;
using Operator.BLL.Pricing;

namespace Operator.BLL.Services
{
    internal sealed class TariffBuilderService : ITariffBuilderService
    {
        private readonly IStore store;
        private readonly ICurrentUser session;
        private readonly IBusinessClock clock;

        public TariffBuilderService(IStore store, ICurrentUser session, IBusinessClock clock)
        {
            this.store = store;
            this.session = session;
            this.clock = clock;
        }

        public TariffQuote Quote(int internetMb, int local, int intercity, int international)
        {
            var price = new TariffPricing(internetMb, local, intercity, international);
            return new TariffQuote(internetMb, local, intercity, international, TariffPricing.BaseFee,
                price.InternetFee, price.LocalFee, price.IntercityFee, price.InternationalFee, price.Total);
        }

        public void Activate(Guid key, long expectedTariffId, TariffQuote quote, string title)
        {
            long clientId = session.Own();
            Guard.Check(quote != null, "Сначала настройте тариф.");
            Guard.Check(!string.IsNullOrWhiteSpace(title), "Введите название тарифа.");

            store.Run(db =>
            {
                Guard.Fresh(db, key);
                var client = Guard.Active(db, clientId);
                Guard.Check(client.TariffId == expectedTariffId, "Текущий тариф изменился. Обновите данные.");
                var price = new TariffPricing(quote.InternetMb, quote.Local, quote.Intercity, quote.International);
                Guard.Check(quote.Total == price.Total, "Стоимость изменилась. Пересчитайте тариф.");
                var old = db.Tariffs.GetById(client.TariffId);
                Guard.Check(old != null, "Текущий тариф не найден.");
                Guard.Check(!price.SameTerms(old), "Эти условия уже действуют. Списание не требуется.");
                Guard.Check(client.Balance >= price.Total, "Недостаточно средств. Пополните счёт в кабинете.");

                int version = 1;

                string name = TariffPricing.MakeName(clientId, title, version);

                var plan = db.Tariffs.GetByName(name);

                while(plan != null && (plan.Active || !TariffRules.Fits(plan, client.Company) || !price.SameTerms(plan) || plan.Fee != price.Total))
                {
                    version++;

                    name = TariffPricing.MakeName(clientId, title, version);

                    plan = db.Tariffs.GetByName(name);
                }
                
                if (plan == null)
                {
                    plan = price.Build(client.Company, name);
                    db.Tariffs.Create(plan);
                }

                client.CurrentTariff = plan;
                AccountLedger.Post(db, clock.UtcNow, key, client, -price.Total, "Tariff", plan.Name);
                return true;
            });
        }
    }
}
