using System;
using Operator.BLL.Validation;
using Operator.Interfaces.Services;

namespace Operator.BLL.Services
{
    internal sealed class BusinessClock : IBusinessClock
    {
        public DateTime UtcNow { get { return DateTime.UtcNow; } }
        public DateTime Today { get { return Rules.Moscow(UtcNow).Date; } }
    }
}
