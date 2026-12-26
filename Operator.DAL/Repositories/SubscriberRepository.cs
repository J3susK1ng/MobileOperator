using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class SubscriberRepository : ISubscriberRepository
    {
        private readonly AppDbContext db;

        public SubscriberRepository(AppDbContext db)
        {
            this.db = db;
        }

        private static readonly Expression<Func<Subscriber, Client>> Card = x => new Client
        {
            Id = x.Id, Name = x.Name, Phone = x.Phone, Company = x.Company,
            TariffId = x.TariffId, Plan = x.CurrentTariff.Name,
            InternetMb = x.CurrentTariff.InternetMb, Local = x.CurrentTariff.Local,
            Intercity = x.CurrentTariff.Intercity, International = x.CurrentTariff.International,
            Balance = x.Balance, Active = x.Active
        };

        public List<Client> GetDirectory()
        {
            return db.Subscribers.AsNoTracking()
                .OrderBy(x => x.Name).ThenBy(x => x.Id).Select(Card).ToList();
        }

        public Client GetActiveCard(long id)
        {
            return db.Subscribers.AsNoTracking()
                .Where(x => x.Id == id && x.Active).Select(Card).SingleOrDefault();
        }

        public Subscriber GetById(long id)
        {
            return db.Subscribers.Find(id);
        }

        public Task<Subscriber> GetByIdAsync(long id, CancellationToken token)
        {
            return db.Subscribers.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, token);
        }

        public Subscriber GetByPhone(string phone)
        {
            return db.Subscribers.AsNoTracking().SingleOrDefault(x => x.Phone == phone);
        }

        public void Create(Subscriber subscriber)
        {
            db.Subscribers.Add(subscriber);
        }
    }
}
