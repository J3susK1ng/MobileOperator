namespace Operator.Domain
{
    public class User
    {
        public long Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public long? SubscriberId { get; set; }
        public Subscriber Subscriber { get; set; }
    }
}
