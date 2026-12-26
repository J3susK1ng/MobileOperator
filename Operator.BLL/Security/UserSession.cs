using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.Services;

namespace Operator.BLL.Security
{
    internal sealed class UserSession : ICurrentUser
    {
        private UserRole role;
        private long? ownId;

        public bool Admin { get { return role == UserRole.Admin; } }
        public string Login { get; private set; }

        public void RequireAdmin()
        {
            Guard.Check(Admin, "Требуются права администратора.");
        }

        public long Own()
        {
            Guard.Check(role == UserRole.Client && ownId.HasValue,
                "Войдите под учётной записью клиента.");
            return ownId.Value;
        }

        internal void Logout()
        {
            Login = null;
            role = UserRole.None;
            ownId = null;
        }

        internal void Start(string login, UserRole userRole, long? clientId)
        {
            Guard.Check((userRole == UserRole.Admin && !clientId.HasValue) ||
                (userRole == UserRole.Client && clientId.HasValue),
                "Роль учётной записи не соответствует абоненту.");
            Login = login;
            role = userRole;
            ownId = clientId;
        }
    }
}
