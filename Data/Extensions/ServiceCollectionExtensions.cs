using Data.Abstractions;
using Data.InMemory;
using Microsoft.Extensions.DependencyInjection;


namespace Data.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Временно регистрируем in-memory реализацию репозитория меню.
        /// </summary>
        public static IServiceCollection AddMenuRepository(this IServiceCollection services)
        {
            services.AddSingleton<IMenuItemRepository, InMemoryMenuItemRepository>();
            return services;
        }
    }
}
