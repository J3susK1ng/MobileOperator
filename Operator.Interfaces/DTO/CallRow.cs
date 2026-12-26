using System;

namespace Operator.Interfaces.DTO
{
    public sealed class CallRow
    {
        public DateTime At { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Direction { get; set; }
        public string Kind { get; set; }
        public int Minutes { get; set; }
        public decimal Charged { get; set; }
    }
}
