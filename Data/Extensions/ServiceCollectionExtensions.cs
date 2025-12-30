using Data.Abstractions;
using Data.Configuration;
using Data.InMemory;
using Data.Pg;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;



namespace Data.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует репозиторий меню.
        /// Если MenuDb:UseInMemory = true, используется in-memory реализация.
        /// Иначе используется PostgreSQL-репозиторий.
        /// </summary>
        public static IServiceCollection AddMenuRepository(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection("MenuDb");

            services.Configure<MenuDbOptions>(section);

            var useInMemory = section.GetValue<bool>("UseInMemory");

            if (useInMemory)
            {
                services.AddSingleton<IMenuItemRepository, InMemoryMenuItemRepository>();
            }
            else
            {
                services.AddScoped<IMenuItemRepository, PgMenuItemRepository>();
            }

            return services;
        }
    }
}
