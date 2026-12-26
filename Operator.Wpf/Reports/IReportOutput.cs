using Operator.Interfaces.DTO;

namespace Operator.Wpf.Reports
{
    public interface IReportOutput
    {
        bool Print(Statement report);
        bool Export(Statement report);
    }
}
