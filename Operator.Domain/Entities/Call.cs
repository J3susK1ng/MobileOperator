using System;

namespace Operator.Domain
{
    public class Call
    {
        public long Id { get; set; }
        public Guid OperationId { get; set; }
        public long CallerId { get; set; }
        public long? ReceiverId { get; set; }
        public string CallerPhone { get; set; }
        public string ReceiverPhone { get; set; }
        public DateTime Started { get; set; }
        public int Minutes { get; set; }
        public int Kind { get; set; }
        public long TariffId { get; set; }
        public long Rate { get; set; }
        public long Cost { get; set; }
        public Subscriber Caller { get; set; }
        public Subscriber Receiver { get; set; }
        public Tariff BilledTariff { get; set; }
    }
}
