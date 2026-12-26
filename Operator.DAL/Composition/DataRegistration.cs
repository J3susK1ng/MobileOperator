using System;
using System.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Operator.DAL.Context;
using Operator.DAL.Repositories;
using Operator.DAL.UnitOfWork;
using Operator.Interfaces.Repositories;

namespace Operator.DAL.Composition
{
    public static class DataRegistration
    {
        public static void CheckContextLifetime(IServiceProvider first, IServiceProvider second)
        {
            var context = first.GetRequiredService<AppDbContext>();
            if (!ReferenceEquals(context, first.GetRequiredService<AppDbContext>()) ||
                ReferenceEquals(context, second.GetRequiredService<AppDbContext>()))
                throw new InvalidOperationException("Проверьте время жизни AppDbContext.");
        }

        public static IServiceCollection AddOperatorData(this IServiceCollection services, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Проверьте строку MobileOperator в App.config.");
            var settings = new SqlConnectionStringBuilder(connectionString);
            if (string.IsNullOrWhiteSpace(settings.DataSource) || string.IsNullOrWhiteSpace(settings.InitialCatalog))
                throw new InvalidOperationException("Укажите экземпляр SQL Server и базу в App.config.");

            services.AddScoped<AppDbContext>(_ => new AppDbContext(settings.ConnectionString));
            services.AddScoped<ISubscriberRepository, SubscriberRepository>();
            services.AddScoped<ITariffRepository, TariffRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICallRepository, CallRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<IEntryRepository, EntryRepository>();
            services.AddScoped<IUnitOfWork, Operator.DAL.UnitOfWork.UnitOfWork>();
            services.AddSingleton<IStore, EfStore>();
            return services;
        }
    }
}
