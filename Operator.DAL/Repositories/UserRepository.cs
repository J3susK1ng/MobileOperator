using System.Data.Entity;
using System.Linq;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class UserRepository : IUserRepository
    {
        private readonly AppDbContext db;

        public UserRepository(AppDbContext db)
        {
            this.db = db;
        }

        public bool HasUsers()
        {
            return db.Users.Any();
        }

        public LoginData GetByLogin(string login)
        {
            return db.Users.AsNoTracking()
                .Where(u => u.Login == login &&
                    ((u.Role == "Admin" && u.SubscriberId == null) ||
                     (u.Role == "Client" && u.SubscriberId != null && u.Subscriber.Active)))
                .Select(u => new LoginData
                {
                    Hash = u.PasswordHash,
                    IsAdmin = u.Role == "Admin",
                    ClientId = u.SubscriberId
                }).SingleOrDefault();
        }

        public void Create(User user)
        {
            db.Users.Add(user);
        }
    }
}
