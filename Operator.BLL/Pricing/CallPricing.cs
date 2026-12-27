using System;
using Operator.Domain;

namespace Operator.BLL.Pricing
{
    internal static class CallPricing
    {
        public static long Rate(Tariff tariff, CallType type)
        {
            if (tariff == null)
                throw new ArgumentNullException(nameof(tariff));

            switch (type)
            {
                case CallType.Local:
                    return tariff.Local;

                case CallType.Intercity:
                    return tariff.Intercity;

                case CallType.International:
                    return tariff.International;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(type));
            }
        }

        public static long Cost(long rate, int minutes)
        {
            if (rate < 0)
                throw new ArgumentOutOfRangeException(nameof(rate));

            if (minutes <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(minutes));

            return checked(rate * minutes);
        }
    }
}