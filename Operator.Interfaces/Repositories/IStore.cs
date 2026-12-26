using System.Threading;
using System.Threading.Tasks;
using System;

namespace Operator.Interfaces.Repositories
{
    public interface IStore
    {
        T Run<T>(Func<IUnitOfWork, T> action);

        Task<T> ReadAsync<T>(Func<IUnitOfWork, CancellationToken, Task<T>> query,
            CancellationToken token);
    }
}
