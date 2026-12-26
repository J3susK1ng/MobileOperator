using System.Collections.Generic;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface ITariffService
    {
        IReadOnlyList<TariffDto> List(bool? isCompany = null);

        IReadOnlyList<TariffDto> ListCustom();
    }
}
