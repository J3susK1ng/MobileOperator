using System;
using System.Globalization;

namespace Operator.Domain
{
    public class Tariff
    {
        public const string CustomPrefix = "Свой тариф · ";
        public static string OwnerPrefix(long subscriberId)
        {
            return CustomPrefix + "#" + subscriberId.ToString(CultureInfo.InvariantCulture) + " ";
        }

        public long Id { get; private set; }
        public string Name { get; private set; }
        public bool Corporate { get; private set; }
        public long Fee { get; private set; }
        public long Local { get; private set; }
        public long Intercity { get; private set; }
        public long International { get; private set; }
        public int InternetMb { get; private set; }
        public bool Active { get; private set; }

        protected Tariff() { }

        public Tariff(long id, string name, bool corporate,
            long fee, long local, long intercity,
            long international, int internetMb)
        {
            Active = true;
            Id = id;
            Name = name;
            Corporate = corporate;
            Fee = fee;
            Local = local;
            Intercity = intercity;
            International = international;
            InternetMb = internetMb;
        }

        public void UpdateDetails(Tariff changes)
        {
            if (changes == null)
                throw new ArgumentNullException(nameof(changes));

            if (!Active || Id != changes.Id ||
                Corporate != changes.Corporate)
                throw new InvalidOperationException(
                    "Проверьте выбранный тариф и тип клиента.");

            Name = changes.Name;
            Fee = changes.Fee;
            Local = changes.Local;
            Intercity = changes.Intercity;
            International = changes.International;
            InternetMb = changes.InternetMb;
        }

        public void Archive()
        {
            Active = false;
        }
    }
}