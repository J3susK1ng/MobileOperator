using Operator.Domain;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using Operator.DAL.Context;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.UnitOfWork
{
    public sealed class EfStore : IStore
    {
        private readonly IServiceScopeFactory scopes;

        public EfStore(IServiceScopeFactory scopes) { this.scopes = scopes; }

        private static void CheckHistory(AppDbContext context)
        {
            if (context.ChangeTracker.Entries().Any(x =>
                (x.Entity is Call || x.Entity is Entry) &&
                (x.State == System.Data.Entity.EntityState.Modified || x.State == System.Data.Entity.EntityState.Deleted)))
                throw new InvalidOperationException("Звонки и проводки нельзя изменять или удалять.");
        }

        public T Run<T>(Func<IUnitOfWork, T> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            try
            {
                using (var scope = scopes.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    using (var tx = context.Database.BeginTransaction(IsolationLevel.Serializable))
                    {
                        T result = action(work);
                        CheckHistory(context);
                        if (context.ChangeTracker.HasChanges()) context.SaveChanges();
                        tx.Commit();
                        return result;
                    }
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new InvalidOperationException("Данные изменились. Обновите окно и проверьте историю.", ex);
            }
            catch (DbEntityValidationException ex)
            {
                throw new InvalidOperationException("Проверьте обязательные поля и длину значений.", ex);
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException || ex is SqlException ||
                ex is DbUpdateException || ex is System.Data.Entity.Core.EntityException)
            {
                var sql = FindSqlException(ex);
                string message;
                switch (sql?.Number)
                {
                    case 2601:
                    case 2627:
                        message = "Такая запись уже существует. Проверьте историю и обновите данные."; break;
                    case 547:
                        message = "Нарушена связь данных или ограничение таблицы."; break;
                    case 1205:
                        message = "Конфликт операций. Обновите данные и повторите."; break;
                    default:
                        message = "Ошибка доступа к SQL Server. Проверьте подключение и историю перед повтором."; break;
                }
                throw new InvalidOperationException(message, ex);
            }
        }

        public async Task<T> ReadAsync<T>(Func<IUnitOfWork, CancellationToken, Task<T>> query,
            CancellationToken token)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));
            token.ThrowIfCancellationRequested();
            try
            {
                using (var scope = scopes.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    await context.Database.Connection.OpenAsync(token).ConfigureAwait(false);
                    using (var tx = context.Database.BeginTransaction(IsolationLevel.RepeatableRead))
                    {
                        var result = await query(work, token).ConfigureAwait(false);
                        token.ThrowIfCancellationRequested();
                        if (context.ChangeTracker.HasChanges())
                            throw new InvalidOperationException("Изменения запрещены в режиме чтения.");
                        tx.Commit();
                        return result;
                    }
                }
            }
            catch (Exception ex) when (FindSqlException(ex) != null ||
                ex is System.Data.Entity.Core.EntityException)
            {
                token.ThrowIfCancellationRequested();
                throw new InvalidOperationException("Ошибка чтения данных. Проверьте подключение к SQL Server.", ex);
            }
        }

        private static SqlException FindSqlException(Exception error)
        {
            for (var e = error; e != null; e = e.InnerException)
                if (e is SqlException sql) return sql;
            return null;
        }
    }
}
