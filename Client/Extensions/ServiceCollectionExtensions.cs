using Client.Abstractions;
using Client.Configurations;
using Client.Fake;
using Client.Grpc;
using Client.Https;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует ISmsApiClient:
        /// - если SmsApi:UseFake = true — FakeSmsApiClient
        /// - иначе, если SmsApi:UseGrpc = true — GrpcSmsApiClient
        /// - иначе HttpSmsApiClient
        /// </summary>
        public static IServiceCollection AddSmsApiClient(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection("SmsApi");

            services.Configure<SmsApiOptions>(section);

            var options = section.Get<SmsApiOptions>() ?? new SmsApiOptions();

            if (options.UseFake)
            {
                services.AddSingleton<ISmsApiClient, FakeSmsApiClient>();
            }
            else if (options.UseGrpc)
            {
                services.AddSingleton<ISmsApiClient, GrpcSmsApiClient>();
            }
            else
            {
                services.AddHttpClient<ISmsApiClient, HttpSmsApiClient>();
            }

            return services;
        }
    }
}
