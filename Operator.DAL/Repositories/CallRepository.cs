using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class CallRepository : ICallRepository
    {
        private readonly AppDbContext db;

        public CallRepository(AppDbContext db)
        {
            this.db = db;
        }

        public Task<List<Call>> GetCallsByPeriodAsync(long subscriberId, DateTime fromUtc, DateTime untilUtc, CancellationToken token)
        {
            return db.Calls.AsNoTracking()
                .Where(c => (c.CallerId == subscriberId || c.ReceiverId == subscriberId)
                    && c.Started >= fromUtc && c.Started < untilUtc)
                .OrderBy(c => c.Started).ThenBy(c => c.Id)
                .ToListAsync(token);
        }

        public void Create(Call call)
        {
            db.Calls.Add(call);
        }
    }
}
