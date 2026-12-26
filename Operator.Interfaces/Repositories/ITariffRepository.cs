using System.Collections.Generic;
using Operator.Domain;

namespace Operator.Interfaces.Repositories
{
    public interface ITariffRepository
    {
        List<Tariff> GetAvailableTariffs(bool? corporate);
        List<Tariff> GetCustomTariffs(long subscriberId);
        Tariff GetById(long id);
        Tariff GetByName(string name);
        void Create(Tariff tariff);
    }
}
