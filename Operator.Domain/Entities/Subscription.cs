using System;

namespace Operator.Domain
{
    public class Subscription
    {
        public long Id { get; set; }
        public long SubscriberId { get; set; }
        public long ServiceId { get; set; }
        public DateTime Started { get; set; }
        public DateTime? Ended { get; set; }
        public Subscriber Subscriber { get; set; }
        public Service Service { get; set; }
    }
}
