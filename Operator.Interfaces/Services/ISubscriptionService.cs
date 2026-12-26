using System;
using System.Collections.Generic;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface ISubscriptionService
    {
        List<Option> Options();
        void SaveOption(long id, string code, string name, string fee, bool active);
        void SwitchOption(Guid key, long id, bool connect, long expectedFee);
    }
}
