using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface ICallRepository
    {
        Task<List<Call>> GetCallsByPeriodAsync(long subscriberId, DateTime fromUtc, DateTime untilUtc, CancellationToken token);
        void Create(Call call);
    }
}
