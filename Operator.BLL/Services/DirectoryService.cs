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
    internal sealed class DirectoryService : IDirectoryService
    {
        private readonly IStore store;
        private readonly ICurrentUser session;

        public DirectoryService(IStore store, ICurrentUser session)
        {
            this.store = store;
            this.session = session;
        }

        public List<Client> Clients()
        {
            session.RequireAdmin();

            var clients = store.Run(db => db.Clients.GetDirectory());

            foreach (var client in clients)
            {
                if (client.Plan != null && client.Plan.StartsWith(TariffPricing.Prefix, StringComparison.Ordinal))
                {
                    client.Plan = "Индивидуальный тариф";
                    client.InternetMb = 0;
                    client.Local = 0;
                    client.Intercity = 0;
                    client.International = 0;
                }
            }

            return clients;
        }

        public void SaveClient(Client item)
        {
            session.RequireAdmin();
            item.Name = Rules.Text(item.Name, 150);
            item.Phone = Rules.Phone(item.Phone);
            store.Run(db =>
            {
                if (item.Id == 0)
                {
                    var plan = db.Tariffs.GetById(item.TariffId);
                    Guard.Check(plan != null && plan.Active && TariffRules.Fits(plan, item.Company),
                        "Выберите тариф подходящего типа.");
                    db.Clients.Create(new Subscriber
                    {
                        Name = item.Name, Phone = item.Phone, Company = item.Company,
                        TariffId = item.TariffId, Balance = 0, Active = item.Active
                    });
                }
                else
                {
                    var old = db.Clients.GetById(item.Id);
                    Guard.Check(old != null && old.Company == item.Company && old.TariffId == item.TariffId,
                        "Тип и тариф заблокированы для прямого изменения. Перечитайте карточку.");
                    old.Name = item.Name;
                    old.Phone = item.Phone;
                    old.Active = item.Active;
                }
                return true;
            });
        }

        public void SavePlan(long id, string name, bool company, string fee,
            string local, string intercity, string international, string mb)
        {
            session.RequireAdmin();
            Guard.Check(!Rules.Text(name, 100).StartsWith(TariffPricing.Prefix.TrimEnd(),
                StringComparison.OrdinalIgnoreCase), "Это название зарезервировано для конструктора.");
            var plan = new Tariff(id, Rules.Text(name, 100), company, Rules.Cents(fee),
                Rules.Cents(local), Rules.Cents(intercity), Rules.Cents(international), Rules.Number(mb, 0));
            store.Run(db =>
            {
                if (id == 0) db.Tariffs.Create(plan);
                else
                {
                    var old = db.Tariffs.GetById(id);
                    Guard.Check(old != null && old.Active, "Тариф недоступен.");
                    old.UpdateDetails(plan);
                }
                return true;
            });
        }

        public void ArchivePlan(long id)
        {
            session.RequireAdmin();
            store.Run(db =>
            {
                var plan = db.Tariffs.GetById(id);
                Guard.Check(plan != null && plan.Active, "Тариф недоступен.");
                plan.Archive();
                return true;
            });
        }
    }
}
