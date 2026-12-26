using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Operator.Domain;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Repositories
{
    public interface ISubscriberRepository
    {
        List<Client> GetDirectory();
        Client GetActiveCard(long id);
        Subscriber GetById(long id);
        Task<Subscriber> GetByIdAsync(long id, CancellationToken token);
        Subscriber GetByPhone(string phone);
        void Create(Subscriber subscriber);
    }
}
