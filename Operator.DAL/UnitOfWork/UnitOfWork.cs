using Operator.Interfaces.Repositories;

namespace Operator.DAL.UnitOfWork
{
    internal sealed class UnitOfWork : IUnitOfWork
    {
        public ISubscriberRepository Clients { get; }
        public ITariffRepository Tariffs { get; }
        public IUserRepository Users { get; }
        public ICallRepository Calls { get; }
        public IServiceRepository Services { get; }
        public ISubscriptionRepository Subscriptions { get; }
        public IEntryRepository Entries { get; }

        public UnitOfWork(
            ISubscriberRepository clients,
            ITariffRepository tariffs,
            IUserRepository users,
            ICallRepository calls,
            IServiceRepository services,
            ISubscriptionRepository subscriptions,
            IEntryRepository entries)
        {
            Clients = clients;
            Tariffs = tariffs;
            Users = users;
            Calls = calls;
            Services = services;
            Subscriptions = subscriptions;
            Entries = entries;
        }
    }
}
