namespace Operator.Domain
{
    public class Subscriber
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public bool Company { get; set; }
        public long TariffId { get; set; }
        public long Balance { get; set; }
        public bool Active { get; set; }
        public Tariff CurrentTariff { get; set; }
    }
}
