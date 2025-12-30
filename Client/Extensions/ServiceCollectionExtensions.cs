using Client.Abstractions;
using Client.Configurations;
using Client.Https;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Register HTTP client for working with SMS API and associates it with ISmsApiClient
        /// </summary>
        public static IServiceCollection AddSmsHttpClient(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var options = new SmsApiOptions();
            configuration.GetSection("SmsApi").Bind(options);

            services.AddSingleton(options);

            services.AddHttpClient<ISmsApiClient, HttpSmsApiClient>();

            return services;
        }
    }
}
