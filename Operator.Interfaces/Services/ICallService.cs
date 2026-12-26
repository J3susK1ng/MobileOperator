using System;

namespace Operator.Interfaces.Services
{
    public interface ICallService
    {
        decimal FinishCall(Guid key, long caller, string phone, string minutes, int type);
    }
}
