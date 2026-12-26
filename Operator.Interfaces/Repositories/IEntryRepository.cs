using System;
using System.Collections.Generic;
using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface IEntryRepository
    {
        bool OperationExists(Guid operationId);
        List<Entry> GetBalanceHistory(long subscriberId, DateTime fromUtc, DateTime untilUtc);
        void Create(Entry entry);
    }
}
