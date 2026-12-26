using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class TariffRepository : ITariffRepository
    {
        private readonly AppDbContext db;

        public TariffRepository(AppDbContext db)
        {
            this.db = db;
        }

        public List<Tariff> GetAvailableTariffs(bool? corporate)
        {
            var tariffs = db.Tariffs.AsNoTracking().Where(t => t.Active && !t.Name.StartsWith(TariffPricing.Prefix));
            if (corporate.HasValue)
            {
                bool required = corporate.Value;
                tariffs = tariffs.Where(t => t.Corporate == required);
            }
            return tariffs.OrderBy(t => t.Fee).ThenBy(t => t.Name).ThenBy(t => t.Id).ToList();
        }

        public List<Tariff> GetCustomTariffs(long subscriberId)
        {
            string prefix = TariffPricing.OwnerPrefix(subscriberId);

            return db.Tariffs.AsNoTracking().Where(t => !t.Active && t.Name.StartsWith(prefix) && db.Subscribers.Any(s => s.Id == subscriberId && s.TariffId == t.Id)).ToList();
        }

        public Tariff GetById(long id)
        {
            return db.Tariffs.Find(id);
        }

        public Tariff GetByName(string name)
        {
            return db.Tariffs.SingleOrDefault(t => t.Name == name);
        }

        public void Create(Tariff tariff)
        {
            db.Tariffs.Add(tariff);
        }
    }
}
