using Operator.Domain;

namespace Operator.BLL.Pricing
{
    internal static class TariffRules
    {
        public static bool Fits(Tariff tariff, bool isCompany)
        {
            return tariff != null &&
                   tariff.Corporate == isCompany;
        }
    }
}