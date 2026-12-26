using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface IAppendOnlyRepository<T> where T : class, IEntity
    {
        bool Any(Expression<Func<T, bool>> predicate);
        T GetById(long id);
        T FirstOrDefault(Expression<Func<T, bool>> predicate);
        List<T> Find(Expression<Func<T, bool>> predicate);
        List<TResult> Select<TResult>(Expression<Func<T, bool>> predicate,
            Expression<Func<T, TResult>> projection);
        Task<List<T>> GetAllAsync(CancellationToken token = default(CancellationToken));
        Task<T> GetByIdAsync(long id, CancellationToken token = default(CancellationToken));
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate,
            CancellationToken token = default(CancellationToken));
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate,
            CancellationToken token = default(CancellationToken));
        void Create(T item);
    }
}
