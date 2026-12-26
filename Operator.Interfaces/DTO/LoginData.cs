namespace Operator.Interfaces.DTO
{
    public sealed class LoginData
    {
        public string Hash { get; set; }
        public long? ClientId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
