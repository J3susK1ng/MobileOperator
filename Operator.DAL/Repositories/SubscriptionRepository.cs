using System.Linq;
using Operator.DAL.Context;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Repositories
{
    internal sealed class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly AppDbContext db;

        public SubscriptionRepository(AppDbContext db)
        {
            this.db = db;
        }

        public Subscription GetActive(long subscriberId, long serviceId)
        {
            return db.Subscriptions.SingleOrDefault(x => x.SubscriberId == subscriberId &&
                x.ServiceId == serviceId && x.Ended == null);
        }

        public void Create(Subscription subscription)
        {
            db.Subscriptions.Add(subscription);
        }
    }
}
