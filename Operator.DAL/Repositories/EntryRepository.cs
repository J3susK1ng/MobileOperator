using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class EntryRepository : IEntryRepository
    {
        private readonly AppDbContext db;

        public EntryRepository(AppDbContext db)
        {
            this.db = db;
        }

        public bool OperationExists(Guid operationId)
        {
            return db.Entries.Any(e => e.OperationId == operationId);
        }

        public List<Entry> GetBalanceHistory(long subscriberId, DateTime fromUtc, DateTime untilUtc)
        {
            return db.Entries.AsNoTracking()
                .Where(e => e.SubscriberId == subscriberId &&
                    e.Occurred >= fromUtc && e.Occurred < untilUtc)
                .OrderByDescending(e => e.Occurred).ThenByDescending(e => e.Id)
                .ToList();
        }

        public void Create(Entry entry)
        {
            db.Entries.Add(entry);
        }
    }
}
