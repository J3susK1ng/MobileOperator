using System;
using System.Configuration;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Operator.BLL.Composition;
using Operator.Interfaces.Services;
using Operator.Wpf.Composition;
using Operator.Wpf.Services;
using Operator.Wpf.ViewModels;
using Operator.Wpf.Views;
using Operator.Wpf.Views.Dialogs;

namespace Operator.Wpf
{
    public partial class App : Application
    {
        private ServiceProvider container;
        private IServiceScope current;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            try
            {
                string connection = ConfigurationManager.ConnectionStrings["MobileOperator"]?.ConnectionString;
                var services = new ServiceCollection();
                services.AddMobileOperator(connection);
                services.AddPresentation();
                container = services.BuildServiceProvider(new ServiceProviderOptions
                {
                    ValidateScopes = true,
                    ValidateOnBuild = true
                });

                if (Array.IndexOf(e.Args, "--check-di") >= 0)
                {
                    ContainerCheck.Run(container);
                    MessageBox.Show("Проверены зависимости и 49 086 комбинаций конструктора тарифов.", "Проверка DI");
                    Shutdown(0);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки приложения. " + ex.GetBaseException().Message,
                    "Запуск", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
                return;
            }
            OpenSession();
        }

        private void OpenSession()
        {
            while (true)
            {
                var scope = container.CreateScope();
                try
                {
                    var provider = scope.ServiceProvider;
                    var identity = provider.GetRequiredService<IIdentityService>();
                    bool first = identity.FirstRun();
                    var login = new CredentialsDialog(first ? "Создание администратора" : "Вход",
                        first ? "Создать и войти" : "Войти", first);
                    if (!login.Request((name, password) => identity.SignIn(name, password, first)))
                    {
                        scope.Dispose();
                        Shutdown();
                        return;
                    }

                    var window = provider.GetRequiredService<MainWindow>();
                    var actions = provider.GetRequiredService<IWindowActions>();
                    var vm = provider.GetRequiredService<MainViewModel>();
                    MainWindow = window;
                    window.DataContext = vm;
                    window.Closed += (sender, args) =>
                    {
                        bool reopen = actions.ReopenLogin;
                        vm.Report.Invalidate();
                        identity.Logout();
                        window.DataContext = null;
                        current = null;
                        scope.Dispose();
                        if (reopen) Dispatcher.BeginInvoke(new Action(OpenSession));
                        else Shutdown();
                    };
                    current = scope;
                    window.Show();
                    return;
                }
                catch (Exception ex)
                {
                    current = null;
                    scope.Dispose();
                    string message = ex is InvalidOperationException || ex is ArgumentException
                        ? ex.Message : "Не удалось выполнить вход. Проверьте подключение к SQL Server.";
                    if (MessageBox.Show(message + Environment.NewLine + "Повторить?",
                        "Вход", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    {
                        Shutdown(1);
                        return;
                    }
                }
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            current?.Dispose();
            container?.Dispose();
            base.OnExit(e);
        }
    }
}
