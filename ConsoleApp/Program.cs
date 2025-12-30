using ConsoleApp;
using Client.Extensions;
using Data.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/test-sms-console-app-.log",      // суффикс -YYYYMMdd.log
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,                  // храним 14 дней, можно поменять
        shared: true)
    .CreateLogger();

var host = Host.CreateDefaultBuilder(args)
    .UseSerilog()                    // <<< вот это критично
    .ConfigureAppConfiguration(cfg =>
    {
        cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        // Логирование через Serilog — отдельная конфигурация AddLogging больше не нужна

        services.AddSmsApiClient(configuration);
        services.AddMenuRepository(configuration);
        services.AddTransient<AppRunner>();
    })
    .Build();

var app = host.Services.GetRequiredService<AppRunner>();
await app.RunAsync();

Log.CloseAndFlush();