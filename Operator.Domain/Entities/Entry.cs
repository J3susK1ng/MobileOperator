using System;

namespace Operator.Domain
{
    public class Entry
    {
        public long Id { get; set; }
        public Guid OperationId { get; set; }
        public long SubscriberId { get; set; }
        public DateTime Occurred { get; set; }
        public string Kind { get; set; }
        public long Amount { get; set; }
        public long BalanceAfter { get; set; }
        public string Note { get; set; }
        public Subscriber Subscriber { get; set; }
    }
}
