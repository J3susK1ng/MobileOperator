namespace Operator.Interfaces.DTO
{
    public sealed class TariffDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public bool Corporate { get; set; }
        public decimal Fee { get; set; }
        public decimal Local { get; set; }
        public decimal Intercity { get; set; }
        public decimal International { get; set; }
        public int InternetMb { get; set; }
    }
}
