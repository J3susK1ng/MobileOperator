using System.Collections.Generic;
namespace Operator.Domain
{
    public class Service
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long Fee { get; set; }
        public bool Active { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
