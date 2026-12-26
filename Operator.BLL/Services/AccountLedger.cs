using System;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.BLL.Services
{
    internal static class AccountLedger
    {
        public static void Post(IUnitOfWork db, DateTime utcNow, Guid key, Subscriber client, long amount,
            string kind, string note, long? tariffId = null)
        {
            client.Balance = checked(client.Balance + amount);
            if (tariffId.HasValue) client.TariffId = tariffId.Value;
            db.Entries.Create(new Entry
            {
                OperationId = key, SubscriberId = client.Id, Occurred = utcNow,
                Kind = kind, Amount = amount, BalanceAfter = client.Balance, Note = note
            });
        }
    }
}
