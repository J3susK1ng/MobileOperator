using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class ServiceRepository : IServiceRepository
    {
        private readonly AppDbContext db;

        public ServiceRepository(AppDbContext db)
        {
            this.db = db;
        }

        public Service GetById(long id)
        {
            return db.Services.Find(id);
        }

        public List<Option> GetCatalog()
        {
            return db.Services.AsNoTracking().OrderBy(x => x.Name).ThenBy(x => x.Id)
                .Select(x => new Option
                {
                    Id = x.Id, Name = x.Name, Code = x.Code,
                    Fee = x.Fee, Active = x.Active, Connected = false
                }).ToList();
        }

        public List<Option> GetForSubscriber(long subscriberId)
        {
            return db.Services.AsNoTracking()
                .Select(x => new Option
                {
                    Id = x.Id, Name = x.Name, Code = x.Code, Fee = x.Fee, Active = x.Active,
                    Connected = x.Subscriptions.Any(s =>
                        s.SubscriberId == subscriberId && s.Ended == null)
                })
                .Where(x => x.Active || x.Connected)
                .OrderBy(x => x.Name).ThenBy(x => x.Id).ToList();
        }

        public void Create(Service service)
        {
            db.Services.Add(service);
        }
    }
}
