using Microsoft.Extensions.Hosting;
using Serilog;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EnvVars.WpfApp.ViewModels;
using EnvVars.WpfApp.Services;
using System.IO;

namespace EnvVars.WpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IHost? AppHost { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppHost = Host.CreateDefaultBuilder(e.Args)
                .ConfigureAppConfiguration((ctx, builder) =>
                {
                    builder.SetBasePath(AppContext.BaseDirectory);
                    builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .UseSerilog((ctx, cfg) =>
                {
                    var logDir = ctx.Configuration["Logging:Directory"] ?? "logs";
                    Directory.CreateDirectory(logDir);

                    var logPath = Path.Combine(
                        logDir,
                        $"test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log");

                    cfg
                        .MinimumLevel.Information()
                        .WriteTo.File(logPath, rollingInterval: RollingInterval.Infinite);
                })
                .ConfigureServices((ctx, services) =>
                {
                    services.AddSingleton<MainWindow>();
                    services.AddSingleton<MainViewModel>();

                    services.AddSingleton<IEnvironmentVariableService, EnvironmentVariableService>();
                })
                .Build();

            AppHost.Start();

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (AppHost is not null)
            {
                await AppHost.StopAsync();
                AppHost.Dispose();
            }

            Log.CloseAndFlush();

            base.OnExit(e);
        }
    }

}
