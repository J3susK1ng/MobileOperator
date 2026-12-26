using System;

namespace Operator.Interfaces.DTO
{
    public sealed class Payment
    {
        public long ClientId { get; set; }
        public string Kind { get; set; }
        public long Amount { get; set; }
        public long After { get; set; }
        public DateTime At { get; set; }
        public string Note { get; set; }
        public decimal Rubles { get { return Amount / 100m; } }
        public decimal Balance { get { return After / 100m; } }
        public string Title
        {
            get
            {
                switch (Kind)
                {
                    case "Opening": return "Начальный остаток";
                    case "TopUp": return "Пополнение";
                    case "Tariff": return "Смена тарифа";
                    case "Call": return "Звонок";
                    case "Service": return "Услуга";
                    default: return Kind;
                }
            }
        }
    }
}
