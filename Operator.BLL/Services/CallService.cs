using System;
using Operator.BLL.Validation;
using Operator.Domain;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;
using Operator.BLL.Pricing;

namespace Operator.BLL.Services
{
    internal sealed class CallService : ICallService
    {
        private readonly IStore store;
        private readonly IBusinessClock clock;
        private readonly ICurrentUser session;

        public CallService(IStore store, ICurrentUser session, IBusinessClock clock)
        {
            this.store = store;
            this.clock = clock;
            this.session = session;
        }

        public decimal FinishCall(Guid key, long caller, string phone, string minutes, int type)
        {
            session.RequireAdmin();
            string target = Rules.Phone(phone);
            int length = Rules.Number(minutes, 1);
            Guard.Check(type >= 0 && type <= 2, "Задайте тип звонка.");
            DateTime end = clock.UtcNow;
            Guard.Check(length <= (end - DateTime.MinValue).TotalMinutes, "Недопустимая длительность.");
            DateTime start = end.AddMinutes(-length);
            return store.Run(db =>
            {
                Guard.Fresh(db, key);
                var callerAccount = Guard.Active(db, caller);
                Guard.Check(callerAccount.Phone != target, "Нельзя позвонить на собственный номер.");
                var to = db.Clients.GetByPhone(target);
                var t = db.Tariffs.GetById(callerAccount.TariffId);
                Guard.Check(t != null, "Тариф не найден.");
                var kind = (CallType)type;
                long rate = CallPricing.Rate(t, kind);
                long cost = CallPricing.Cost(rate, length);
                db.Calls.Create(new Call
                {
                    OperationId = key, CallerId = callerAccount.Id, ReceiverId = to?.Id,
                    CallerPhone = callerAccount.Phone, ReceiverPhone = target, Started = start,
                    Minutes = length, Kind = type, TariffId = t.Id,
                    Rate = rate, Cost = cost
                });
                AccountLedger.Post(db, end, key, callerAccount, -cost, "Call", target);
                return cost / 100m;
            });
        }
    }
}
