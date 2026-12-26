using System;
using System.Collections.Generic;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;

namespace Operator.BLL.Services
{
    internal sealed class SubscriptionService : ISubscriptionService
    {
        private readonly IStore store;
        private readonly IBusinessClock clock;
        private readonly ICurrentUser session;

        public SubscriptionService(IStore store, ICurrentUser session, IBusinessClock clock)
        {
            this.store = store;
            this.clock = clock;
            this.session = session;
        }

        public List<Option> Options()
        {
            bool admin = session.Admin;
            long clientId = admin ? 0L : session.Own();
            return store.Run(db =>
            {
                if (!admin) Guard.Active(db, clientId);
                return admin ? db.Services.GetCatalog() : db.Services.GetForSubscriber(clientId);
            });
        }

        public void SaveOption(long id, string code, string name, string fee, bool active)
        {
            session.RequireAdmin();
            string serviceCode = Rules.Text(code, 30).ToUpperInvariant();
            string title = Rules.Text(name, 100);
            long price = Rules.Cents(fee);
            store.Run(db =>
            {
                var option = id == 0 ? new Service { Code = serviceCode } : db.Services.GetById(id);
                Guard.Check(option != null && option.Code == serviceCode, "Проверьте код услуги.");
                option.Name = title;
                option.Fee = price;
                option.Active = active;
                if (id == 0) db.Services.Create(option);
                return true;
            });
        }

        public void SwitchOption(Guid key, long id, bool connect, long expectedFee)
        {
            long client = session.Own();
            store.Run(db =>
            {
                Guard.Fresh(db, key);
                var c = Guard.Active(db, client);
                var option = db.Services.GetById(id);
                var current = db.Subscriptions.GetActive(client, id);
                Guard.Check(option != null && (current == null) == connect,
                    "Проверьте текущее состояние услуги.");
                if (connect)
                {
                    Guard.Check(option.Fee == expectedFee, "Цена изменилась. Обновите список услуг.");
                    Guard.Check(option.Active, "Услуга закрыта для подключения.");
                    Guard.Check(option.Fee == 0 || c.Balance >= option.Fee, "Недостаточно средств.");
                    db.Subscriptions.Create(new Subscription
                    {
                        SubscriberId = client, ServiceId = id, Started = clock.UtcNow
                    });
                }
                else
                {
                    current.Ended = clock.UtcNow;
                }
                string note = (connect ? "Подключение " : "Отключение ") + option.Name;
                AccountLedger.Post(db, clock.UtcNow, key, c, connect ? -option.Fee : 0L, "Service", note, null);
                return true;
            });
        }
    }
}
