using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface IRepository<T> : IAppendOnlyRepository<T> where T : class, IEntity
    {
        void Update(T item);
        void Delete(T item);
    }
}
