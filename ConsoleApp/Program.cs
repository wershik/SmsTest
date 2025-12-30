using ConsoleApp;
using Client.Extensions;
using Data.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(cfg =>
    {
        cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        /// TODO: Логирование в файл
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddConsole();
        });

        //services.AddSmsHttpClient(configuration);
        services.AddSmsApiClient(configuration);

        /// TODO: Репозиторий меню Postgre
        services.AddMenuRepository();

        services.AddTransient<AppRunner>();
    })
    .Build();

var app = host.Services.GetRequiredService<AppRunner>();
await app.RunAsync();