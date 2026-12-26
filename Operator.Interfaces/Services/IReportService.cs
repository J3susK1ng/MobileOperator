using System.Threading;
using System.Threading.Tasks;
using System;
using Operator.Interfaces.DTO;

namespace Operator.Interfaces.Services
{
    public interface IReportService
    {
        Task<Statement> ReportAsync(long? requested, DateTime first, DateTime last, CancellationToken token);
    }
}
