namespace Operator.Interfaces.Services
{
    public interface ICurrentUser
    {
        bool Admin { get; }
        string Login { get; }
        void RequireAdmin();
        long Own();
    }
}
