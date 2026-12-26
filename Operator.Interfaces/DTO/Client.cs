namespace Operator.Interfaces.DTO
{
    public sealed class Client
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public bool Company { get; set; }
        public long TariffId { get; set; }
        public string Plan { get; set; }
        public int InternetMb { get; set; }
        public long Local { get; set; }
        public long Intercity { get; set; }
        public long International { get; set; }
        public long Balance { get; set; }
        public decimal Rubles { get { return Balance / 100m; } }
        public bool Active { get; set; }
        public string Label { get { return Name + "   " + Phone; } }
    }
}
