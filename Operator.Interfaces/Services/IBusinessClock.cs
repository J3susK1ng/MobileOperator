using System;

namespace Operator.Interfaces.Services
{
    public interface IBusinessClock
    {
        DateTime Today { get; }
        DateTime UtcNow { get; }
    }
}
