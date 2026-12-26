using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class EfRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly AppDbContext context;
        private readonly DbSet<T> set;

        public EfRepository(AppDbContext context)
        {
            this.context = context;
            set = context.Set<T>();
        }

        public bool Any(Expression<Func<T, bool>> predicate)
        {
            return set.Any(predicate);
        }

        // Единичные сущности отслеживаются до завершения операции.
        public T GetById(long id) { return set.Find(id); }

        public T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return set.FirstOrDefault(predicate);
        }

        public List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return set.AsNoTracking().Where(predicate).ToList();
        }

        public List<TResult> Select<TResult>(Expression<Func<T, bool>> predicate,
            Expression<Func<T, TResult>> projection)
        {
            return set.AsNoTracking().Where(predicate).Select(projection).ToList();
        }

        public Task<List<T>> GetAllAsync(CancellationToken token = default(CancellationToken))
        {
            return set.AsNoTracking().ToListAsync(token);
        }

        public Task<T> GetByIdAsync(long id, CancellationToken token = default(CancellationToken))
        {
            return set.FindAsync(token, id);
        }

        public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate,
            CancellationToken token = default(CancellationToken))
        {
            return set.AsNoTracking().Where(predicate).ToListAsync(token);
        }

        public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate,
            CancellationToken token = default(CancellationToken))
        {
            return set.FirstOrDefaultAsync(predicate, token);
        }

        public void Create(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            set.Add(item);
        }

        private T Existing(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (typeof(T) == typeof(Call) || typeof(T) == typeof(Entry))
                throw new InvalidOperationException("Изменение записей журнала запрещено.");
            var current = set.Find(item.Id);
            if (current == null) throw new InvalidOperationException("Запись не найдена.");
            return current;
        }

        public void Update(T item)
        {
            var current = Existing(item);
            if (!ReferenceEquals(current, item))
                context.Entry(current).CurrentValues.SetValues(item);
        }

        public void Delete(T item)
        {
            set.Remove(Existing(item));
        }
    }
}
