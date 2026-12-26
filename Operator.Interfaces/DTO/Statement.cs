using System.Collections.Generic;
using System.Linq;

namespace Operator.Interfaces.DTO
{
    public sealed class Statement
    {
        public string Title { get; set; }
        public List<CallRow> Rows { get; set; }
        public long Minutes { get { return Rows.Sum(x => (long)x.Minutes); } }
        public decimal Total { get { return Rows.Sum(x => x.Charged); } }
        public string Summary
        {
            get
            {
                return string.Format("Звонков: {0}    Минут: {1}    Списано: {2:N2} ₽",
                Rows.Count, Minutes, Total);
            }
        }
    }
}
