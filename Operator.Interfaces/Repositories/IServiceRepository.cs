using System.Collections.Generic;
using Operator.Domain;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Repositories
{
    public interface IServiceRepository
    {
        Service GetById(long id);
        List<Option> GetCatalog();
        List<Option> GetForSubscriber(long subscriberId);
        void Create(Service service);
    }
}
