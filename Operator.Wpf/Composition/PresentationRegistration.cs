using Microsoft.Extensions.DependencyInjection;
using Operator.Wpf.Reports;
using Operator.Wpf.Services;
using Operator.Wpf.ViewModels;
using Operator.Wpf.Views;

namespace Operator.Wpf.Composition
{
    internal static class PresentationRegistration
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddScoped<MainWindow>();
            services.AddScoped<IWindowActions, WindowActions>();
            services.AddScoped<IReportOutput, ReportOutput>();
            services.AddScoped<TariffsViewModel>();
            services.AddScoped<ClientsViewModel>();
            services.AddScoped<AccountViewModel>();
            services.AddScoped<TariffBuilderViewModel>();
            services.AddScoped<CallsViewModel>();
            services.AddScoped<SubscriptionsViewModel>();
            services.AddScoped<ReportViewModel>();
            services.AddScoped<WorkspaceTabs>();
            services.AddScoped<MainViewModel>();
            return services;
        }
    }
}
