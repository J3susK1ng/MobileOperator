using Operator.Domain;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Repositories
{
    public interface IUserRepository
    {
        bool HasUsers();
        LoginData GetByLogin(string login);
        void Create(User user);
    }
}
