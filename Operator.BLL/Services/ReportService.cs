using System.Threading;
using System.Threading.Tasks;
using System;
using System.Linq;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;

namespace Operator.BLL.Services
{
    internal sealed class ReportService : IReportService
    {
        private readonly IStore store;
        private readonly ICurrentUser session;

        public ReportService(IStore store, ICurrentUser session)
        {
            this.store = store;
            this.session = session;
        }

        public Task<Statement> ReportAsync(long? requested, DateTime first, DateTime last, CancellationToken token)
        {
            Guard.Dates(first, last);
            long id;
            bool admin = session.Admin;
            if (admin)
            {
                Guard.Check(requested.HasValue, "Выберите клиента отчёта.");
                id = requested.Value;
            }
            else
            {
                id = session.Own();
                Guard.Check(!requested.HasValue || requested.Value == id, "Доступ к чужому отчёту запрещён.");
            }
            return store.ReadAsync(async (db, ct) =>
            {
                var client = await db.Clients.GetByIdAsync(id, ct).ConfigureAwait(false);
                Guard.Check(client != null && (admin || client.Active), "Клиент не найден или заблокирован.");
                var start = Rules.Utc(first.Date);
                var until = Rules.Utc(last.Date.AddDays(1));
                var calls = await db.Calls.GetCallsByPeriodAsync(id, start, until, ct)
                    .ConfigureAwait(false);
                string[] types = { "По городу", "Междугородний", "Международный" };
                return new Statement
                {
                    Title = client.Name + "   " + client.Phone + "    " + first.ToString("dd.MM.yyyy") + " — " + last.ToString("dd.MM.yyyy"),
                    Rows = calls.Select(c => new CallRow
                    {
                        At = Rules.Moscow(c.Started),
                        From = c.CallerPhone,
                        To = c.ReceiverPhone,
                        Direction = c.CallerId == id ? "Исходящий" : "Входящий",
                        Kind = types[c.Kind],
                        Minutes = c.Minutes,
                        Charged = c.CallerId == id ? c.Cost / 100m : 0m
                    }).ToList()
                };
            }, token);
        }
    }
}
