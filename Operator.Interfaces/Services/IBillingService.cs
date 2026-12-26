using System;
using System.Collections.Generic;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface IBillingService
    {
        long ParseAmount(string input);
        Client Me();
        List<Payment> History(DateTime first, DateTime last);
        void TopUp(Guid key, long amount);
        void Change(Guid key, long tariffId, long expectedFee);
    }
}
