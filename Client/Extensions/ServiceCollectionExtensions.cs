using Client.Abstractions;
using Client.Configurations;
using Client.Https;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Client.Fake;

namespace Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует ISmsApiClient.
        /// Если SmsApi:UseFake = true, используется фейковая реализация для тестов.
        /// Иначе используется HTTP-клиент.
        /// </summary>
        public static IServiceCollection AddSmsApiClient(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection("SmsApi");

            // стандартный options pattern
            services.Configure<SmsApiOptions>(section);

            var useFake = section.GetValue<bool>("UseFake");

            if (useFake)
            {
                services.AddSingleton<ISmsApiClient, FakeSmsApiClient>();
            }
            else
            {
                services.AddHttpClient<ISmsApiClient, HttpSmsApiClient>();
            }

            return services;
        }
    }
}
