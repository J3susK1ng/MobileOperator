using System;
using Operator.BLL.Security;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;

namespace Operator.BLL.Services
{
    internal sealed class IdentityService : IIdentityService
    {
        private readonly IStore store;
        private readonly UserSession session;

        public IdentityService(IStore store, UserSession session)
        {
            this.store = store;
            this.session = session;
        }

        public bool Admin { get { return session.Admin; } }
        public string Login { get { return session.Login; } }
        public void Logout() { session.Logout(); }
        public bool FirstRun() { return store.Run(db => !db.Users.HasUsers()); }

        public void SignIn(string login, string password, bool createFirst)
        {
            Logout();
            login = Rules.Text(login, 64);
            if (createFirst)
            {
                string hash = PasswordHasher.Hash(password);
                store.Run(db =>
                {
                    Guard.Check(!db.Users.HasUsers(), "Администратор уже создан. Откройте вход заново.");
                    db.Users.Create(new User { Login = login, PasswordHash = hash, Role = "Admin" });
                    return true;
                });
                session.Start(login, UserRole.Admin, null);
            }
            else
            {
                var user = store.Run(db => db.Users.GetByLogin(login));
                Guard.Check(user != null && PasswordHasher.Verify(password, user.Hash), "Неверный логин или пароль.");
                session.Start(login, user.IsAdmin ? UserRole.Admin : UserRole.Client, user.ClientId);
            }
        }

        public void RegisterClient(long clientId, string login, string password)
        {
            session.RequireAdmin();
            login = Rules.Text(login, 64);
            string hash = PasswordHasher.Hash(password);
            store.Run(db =>
            {
                Guard.Active(db, clientId);
                db.Users.Create(new User
                {
                    Login = login, PasswordHash = hash, SubscriberId = clientId, Role = "Client"
                });
                return true;
            });
        }
    }
}
