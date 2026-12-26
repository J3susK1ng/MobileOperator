namespace Operator.Interfaces.Services
{
    public interface IIdentityService
    {
        bool Admin { get; }
        bool FirstRun();
        void SignIn(string login, string password, bool createFirst);
        void RegisterClient(long clientId, string login, string password);
        void Logout();
        string Login { get; }
    }
}
