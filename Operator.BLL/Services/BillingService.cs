using System.Linq;
using System;
using System.Collections.Generic;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;
using Operator.BLL.Pricing;

namespace Operator.BLL.Services
{
    internal sealed class BillingService : IBillingService
    {
        private readonly IStore store;
        private readonly IBusinessClock clock;
        private readonly ICurrentUser session;

        public BillingService(IStore store, ICurrentUser session, IBusinessClock clock)
        {
            this.store = store;
            this.clock = clock;
            this.session = session;
        }

        public long ParseAmount(string input) { return Rules.Cents(input); }

        public Client Me()
        {
            long id = session.Own();
            return store.Run(db =>
            {
                var card = db.Clients.GetActiveCard(id);
                Guard.Check(card != null, "Абонент не найден или заблокирован.");
                card.Plan = TariffPricing.DisplayName(card.Plan);
                return card;
            });
        }

        public List<Payment> History(DateTime first, DateTime last)
        {
            Guard.Dates(first, last);
            long id = session.Own();
            return store.Run(db =>
            {
                Guard.Active(db, id);
                var start = Rules.Utc(first.Date);
                var until = Rules.Utc(last.Date.AddDays(1));
                return db.Entries.GetBalanceHistory(id, start, until)
                    .Select(x => new Payment
                    {
                        ClientId = x.SubscriberId, Kind = x.Kind, Amount = x.Amount,
                        After = x.BalanceAfter, At = Rules.Moscow(x.Occurred), Note = x.Kind == "Tariff" ? TariffPricing.DisplayName(x.Note ?? "") : x.Note ?? ""
                    }).ToList();
            });
        }

        public void TopUp(Guid key, long amount)
        {
            long id = session.Own();
            Guard.Check(amount > 0 && amount <= 100000000000L, "Проверьте сумму пополнения.");
            store.Run(db =>
            {
                Guard.Fresh(db, key);
                Subscriber c = Guard.Active(db, id);
                AccountLedger.Post(db, clock.UtcNow, key, c, amount, "TopUp", "Пополнение", null);
                return true;
            });
        }

        public void Change(Guid key, long tariffId, long expectedFee)
        {
            long id = session.Own();
            store.Run(db =>
            {
                Guard.Fresh(db, key);
                Subscriber c = Guard.Active(db, id);
                Tariff t = db.Tariffs.GetById(tariffId);
                Guard.Check(t != null && t.Active && TariffRules.Fits(t, c.Company), "Тариф недоступен для этого типа клиента.");
                Guard.Check(t.Fee == expectedFee, "Цена изменилась. Обновите список тарифов.");
                Guard.Check(t.Id != c.TariffId, "Тариф уже подключён.");
                Guard.Check(t.Fee == 0 || c.Balance >= t.Fee, "Недостаточно средств.");
                AccountLedger.Post(db, clock.UtcNow, key, c, -t.Fee, "Tariff", t.Name, t.Id);
                return true;
            });
        }
    }
}
