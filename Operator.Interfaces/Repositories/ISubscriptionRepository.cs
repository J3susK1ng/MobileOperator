using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface ISubscriptionRepository
    {
        Subscription GetActive(long subscriberId, long serviceId);
        void Create(Subscription subscription);
    }
}
