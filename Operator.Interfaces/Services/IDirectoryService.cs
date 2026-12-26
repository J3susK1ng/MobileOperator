using System.Collections.Generic;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface IDirectoryService
    {
        List<Client> Clients();
        void SaveClient(Client item);
        void SavePlan(long id, string name, bool company, string fee,
            string local, string intercity, string international, string mb);
        void ArchivePlan(long id);
    }
}
