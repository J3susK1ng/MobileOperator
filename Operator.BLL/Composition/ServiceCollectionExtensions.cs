using Microsoft.Extensions.DependencyInjection;
using Operator.BLL.Security;
using Operator.BLL.Services;
using Operator.DAL.Composition;
using Operator.Interfaces.Services;

namespace Operator.BLL.Composition
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMobileOperator(this IServiceCollection services, string connectionString)
        {
            services.AddOperatorData(connectionString);
            services.AddSingleton<IBusinessClock, BusinessClock>();
            services.AddScoped<UserSession>();
            services.AddScoped<ICurrentUser>(provider => provider.GetRequiredService<UserSession>());
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<ITariffBuilderService, TariffBuilderService>();
            services.AddScoped<ITariffService, TariffService>();
            services.AddScoped<IDirectoryService, DirectoryService>();
            services.AddScoped<IBillingService, BillingService>();
            services.AddScoped<ICallService, CallService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IReportService, ReportService>();
            return services;
        }
    }
}
