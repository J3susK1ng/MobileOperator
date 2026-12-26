namespace Operator.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        ISubscriberRepository Clients { get; }
        ITariffRepository Tariffs { get; }
        IUserRepository Users { get; }
        ICallRepository Calls { get; }
        IServiceRepository Services { get; }
        ISubscriptionRepository Subscriptions { get; }
        IEntryRepository Entries { get; }
    }
}
