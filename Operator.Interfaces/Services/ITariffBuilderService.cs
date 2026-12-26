using System;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface ITariffBuilderService
    {
        TariffQuote Quote(int internetMb, int local, int intercity, int international);
        void Activate(Guid key, long expectedTariffId, TariffQuote quote, string title);
    }
}
