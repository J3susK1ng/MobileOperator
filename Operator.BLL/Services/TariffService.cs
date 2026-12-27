using System.Collections.Generic;
using System.Linq;
using Operator.Domain;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;
using Operator.BLL.Pricing;

namespace Operator.BLL.Services
{
    public sealed class TariffService : ITariffService
    {
        private readonly IStore store;
        private readonly ICurrentUser session;

        public TariffService(IStore store, ICurrentUser session)
        {
            this.store = store;
            this.session = session;
        }

        public IReadOnlyList<TariffDto> List(bool? isCompany = null)
        {
            return store.Run(db => db.Tariffs.GetAvailableTariffs(isCompany))
                .Select(ToDto).ToList();
        }

        public IReadOnlyList<TariffDto> ListCustom()
        {
            if (session.Admin)
                return new List<TariffDto>();

            long subscriberId = session.Own();

            return store.Run(db =>
            db.Tariffs.GetCustomTariffs(subscriberId))
                .Select(ToDto)
                .ToList();
        }
        private static TariffDto ToDto(Tariff t)
        {
            return new TariffDto
            {
                Id = t.Id,
                Name = TariffPricing.DisplayName(t.Name),
                Corporate = t.Corporate,
                Fee = t.Fee / 100m,
                Local = t.Local / 100m,
                Intercity = t.Intercity / 100m,
                International = t.International / 100m,
                InternetMb = t.InternetMb
            };
        }
    }
}
