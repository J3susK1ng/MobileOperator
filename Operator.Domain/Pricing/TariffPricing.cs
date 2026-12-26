using System;
using System.Globalization;

namespace Operator.Domain
{
    public sealed class TariffPricing
    {
        public const string Prefix = "Свой тариф · ";
        public const long BaseFee = 5000;
        private const long BlockFee = 500;
        private const long RateStepFee = 1000;

        public int InternetMb { get; }
        public int Local { get; }
        public int Intercity { get; }
        public int International { get; }
        public long InternetFee { get; }
        public long LocalFee { get; }
        public long IntercityFee { get; }
        public long InternationalFee { get; }
        public long Total { get; }

        public TariffPricing(int internetMb, int local, int intercity, int international)
        {
            if (internetMb < 0 || internetMb > 51200 || internetMb % 512 != 0)
                throw new ArgumentException("Выберите от 0 до 51 200 МБ с шагом 512 МБ.");
            InternetMb = internetMb;
            Local = local;
            Intercity = intercity;
            International = international;
            InternetFee = internetMb / 512 * BlockFee;
            LocalFee = Premium(local, 50, 250, 25);
            IntercityFee = Premium(intercity, 100, 500, 50);
            InternationalFee = Premium(international, 500, 3000, 500);
            Total = checked(BaseFee + InternetFee + LocalFee + IntercityFee + InternationalFee);
        }

        private static long Premium(int rate, int min, int max, int step)
        {
            if (rate < min || rate > max || (max - rate) % step != 0)
                throw new ArgumentException("Недопустимая ставка или шаг цены минуты.");
            return (max - rate) / step * RateStepFee;
        }

        public static string OwnerPrefix(long clientId)
        {
            return Prefix + "#" + clientId.ToString(CultureInfo.InvariantCulture) + " ";
        }

        public static string MakeName(long clientId, string title, int version = 1)
        {
            string versionText = version == 1 ? "" : "v" + version.ToString(CultureInfo.InvariantCulture) + " ";

            string name = OwnerPrefix(clientId) + versionText + ". " + Rules.Text(title, 60);

            return Rules.Text(name, 100);
        }

        public static string DisplayName(string value)
        {
            string start = Prefix + "#";

            if (string.IsNullOrEmpty(value) ||
                !value.StartsWith(start, StringComparison.Ordinal))
                return value;

            const string separator = " . ";

            int index = value.IndexOf(
                separator,
                start.Length,
                StringComparison.Ordinal);

            return index < 0
                ? value
                : value.Substring(index + separator.Length);
        }

        public bool SameTerms(Tariff plan)
        {
            return plan != null && plan.InternetMb == InternetMb && plan.Local == Local &&
                plan.Intercity == Intercity && plan.International == International;
        }

        public Tariff Build(bool company, string name)
        {
            var plan = new Tariff(0, name, company, Total, Local, Intercity, International, InternetMb);
            plan.Archive();
            return plan;
        }
    }
}
