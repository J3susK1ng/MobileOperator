namespace Operator.Wpf.ViewModels
{
    public sealed class WorkspaceTabs
    {
        public TariffsViewModel Tariffs { get; }
        public ClientsViewModel Clients { get; }
        public AccountViewModel Account { get; }
        public TariffBuilderViewModel Builder { get; }
        public CallsViewModel Calls { get; }
        public SubscriptionsViewModel Subscriptions { get; }
        public ReportViewModel Report { get; }

        public WorkspaceTabs(TariffsViewModel tariffs, ClientsViewModel clients,
            AccountViewModel account, TariffBuilderViewModel builder, CallsViewModel calls,
            SubscriptionsViewModel subscriptions, ReportViewModel report)
        {
            Tariffs = tariffs;
            Clients = clients;
            Account = account;
            Builder = builder;
            Calls = calls;
            Subscriptions = subscriptions;
            Report = report;
        }
    }
}
