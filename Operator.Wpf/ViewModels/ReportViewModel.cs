using System.Threading;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;
using Operator.Wpf.Reports;
using Operator.Wpf.Commands;

namespace Operator.Wpf.ViewModels
{
    public sealed class ReportViewModel : TabViewModel
    {
        private readonly IReportService api;

        public ReportViewModel(IReportService api, IReportOutput output, IBusinessClock clock)
        {
            var today = clock.Today;
            this.api = api;
            this.output = output;
            first = today.AddMonths(-1);
            last = today;
            BuildReport = new AsyncRelayCommand(BuildAsync, ex => SetProgress(Error(ex)));
            CancelReport = new RelayCommand(Invalidate);
        }

        public List<Client> Clients { get; private set; }

        internal void Load(List<Client> clients)
        {
            Clients = clients;
            Subject = null;
            Invalidate();
            Notify();
        }

        private readonly IReportOutput output;
        private DateTime? first, last;
        private Client subject;
        public Statement Result { get; private set; }
        public bool Ready { get { return Result != null; } }

        private CancellationTokenSource pending;
        public bool IsLoading { get { return pending != null; } }
        public string Progress { get; private set; }

        private void SetProgress(string text)
        {
            Progress = text;
            Notify(nameof(Progress));
        }

        internal void Invalidate()
        {
            pending?.Cancel();
            SetProgress("");
            Result = null;
            Notify(nameof(Result)); Notify(nameof(Ready));
        }
        public DateTime? ReportFrom
        {
            get { return first; }
            set { if (first != value) { first = value; Invalidate(); } }
        }
        public DateTime? ReportTo
        {
            get { return last; }
            set { if (last != value) { last = value; Invalidate(); } }
        }
        public Client Subject
        {
            get { return subject; }
            set { if (subject != value) { subject = value; Invalidate(); } }
        }

        public ICommand BuildReport { get; }
        public ICommand CancelReport { get; }

        private async Task BuildAsync()
        {
            Invalidate();
            Status("");
            Need(first.HasValue && last.HasValue, "Выберите обе даты.");
            using (var request = new CancellationTokenSource())
            {
                pending = request;
                Notify(nameof(IsLoading));
                SetProgress("Загружаем детализацию…");
                try
                {
                    var statement = await api.ReportAsync(subject?.Id, first.Value,
                        last.Value, request.Token);
                    if (request.IsCancellationRequested) return;
                    Result = statement;
                    Notify(nameof(Result));
                    Notify(nameof(Ready));
                    SetProgress(statement.Rows.Count == 0 ? "Звонков за выбранный период нет." : "");
                }
                catch (Exception) when (request.IsCancellationRequested)
                {
                }
                finally
                {
                    pending = null;
                    Notify(nameof(IsLoading));
                }
            }
        }

        private void Output(bool print)
        {
            Need(Ready, "Сначала сформируйте отчёт.");
            try
            {
                bool ok = print ? output.Print(Result) : output.Export(Result);
                Status(ok ? (print ? "Отчёт передан на печать." : "Файл XLSX сохранён.") : "Отменено.");
            }
            catch (UnauthorizedAccessException) { Status("Нет доступа к папке. Выберите другую."); }
            catch (IOException) { Status("Закройте занятый файл или выберите другое имя."); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.GetType().Name);
                Status("Не удалось вывести отчёт. Проверьте путь или принтер.");
            }
        }

        public ICommand Export { get { return Cmd(() => Output(false)); } }
        public ICommand Print { get { return Cmd(() => Output(true)); } }
    }
}
