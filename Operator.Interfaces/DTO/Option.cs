namespace Operator.Interfaces.DTO
{
    public sealed class Option
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long Fee { get; set; }
        public decimal Price { get { return Fee / 100m; } }
        public bool Active { get; set; }
        public bool Connected { get; set; }
    }
}
