using System;
using Microsoft.Extensions.DependencyInjection;
using Operator.DAL.Composition;
using Operator.Interfaces.Repositories;
using Operator.Interfaces.Services;

namespace Operator.BLL.Composition
{
    public static class ContainerCheck
    {
        public static void Run(IServiceProvider root)
        {
            using (var first = root.CreateScope())
            using (var second = root.CreateScope())
            {
                var a = first.ServiceProvider;
                var b = second.ServiceProvider;
                CheckLifetime<IStore>(a, b, true);
                CheckLifetime<ICurrentUser>(a, b, false);
                CheckLifetime<IIdentityService>(a, b, false);
                CheckLifetime<ITariffBuilderService>(a, b, false);
                CheckPrices(a.GetRequiredService<ITariffBuilderService>());
                DataRegistration.CheckContextLifetime(a, b);
                CheckLifetime<IUnitOfWork>(a, b, false);
                var work = a.GetRequiredService<IUnitOfWork>();
                CheckRepository<ISubscriberRepository>(a, b, work.Clients);
                CheckRepository<ITariffRepository>(a, b, work.Tariffs);
                CheckRepository<IUserRepository>(a, b, work.Users);
                CheckRepository<ICallRepository>(a, b, work.Calls);
                CheckRepository<IServiceRepository>(a, b, work.Services);
                CheckRepository<ISubscriptionRepository>(a, b, work.Subscriptions);
                CheckRepository<IEntryRepository>(a, b, work.Entries);
            }
        }

        private static void CheckPrices(ITariffBuilderService api)
        {
            for (int blocks = 0; blocks <= 100; blocks++)
            for (int city = 0; city <= 8; city++)
            for (int inter = 0; inter <= 8; inter++)
            for (int world = 0; world <= 5; world++)
            {
                var quote = api.Quote(blocks * 512, 50 + 25 * city, 100 + 50 * inter, 500 + 500 * world);
                long expected = 5000L + 500L * blocks + 1000L * (21 - city - inter - world);
                if (quote.Total != expected || quote.BaseFee + quote.InternetFee + quote.LocalFee +
                    quote.IntercityFee + quote.InternationalFee != expected)
                    throw new InvalidOperationException("Ошибка расчёта тарифа.");
            }

            var a = api.Quote(10240, 150, 300, 2000);
            var b = api.Quote(10240, 125, 300, 2000);
            if (a.Total != 25000 || b.Total != 26000 || a.Total + 40 * a.Local != b.Total + 40 * b.Local)
                throw new InvalidOperationException("Проверьте пример для 40 минут.");

            ExpectInvalid(() => api.Quote(-512, 150, 300, 2000));
            ExpectInvalid(() => api.Quote(513, 150, 300, 2000));
            ExpectInvalid(() => api.Quote(51712, 150, 300, 2000));
            ExpectInvalid(() => api.Quote(10240, 151, 300, 2000));
            ExpectInvalid(() => api.Quote(10240, 150, 50, 2000));
            ExpectInvalid(() => api.Quote(10240, 150, 300, 3500));
        }

        private static void ExpectInvalid(Action test)
        {
            try { test(); }
            catch (ArgumentException) { return; }
            throw new InvalidOperationException("Конструктор принял недопустимые параметры.");
        }

        private static void CheckLifetime<T>(IServiceProvider a, IServiceProvider b, bool shared)
            where T : class
        {
            var value = a.GetRequiredService<T>();
            if (!ReferenceEquals(value, a.GetRequiredService<T>()) ||
                ReferenceEquals(value, b.GetRequiredService<T>()) != shared)
                throw new InvalidOperationException("Проверьте время жизни " + typeof(T).Name);
        }

        private static void CheckRepository<T>(IServiceProvider a, IServiceProvider b,
            T actual) where T : class
        {
            CheckLifetime<T>(a, b, false);
            if (!ReferenceEquals(actual, a.GetRequiredService<T>()))
                throw new InvalidOperationException("Проверьте репозиторий " + typeof(T).Name);
        }
    }
}
