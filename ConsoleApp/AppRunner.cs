using Client.Abstractions;
using Data.Abstractions;
using Microsoft.Extensions.Logging;

namespace ConsoleApp
{
    public class AppRunner
    {
        private readonly ISmsApiClient _smsApiClient;
        private readonly IMenuItemRepository _menuRepository;
        private readonly ILogger<AppRunner> _logger;

        public AppRunner(
            ISmsApiClient smsApiClient,
            IMenuItemRepository menuRepository,
            ILogger<AppRunner> logger)
        {
            _smsApiClient = smsApiClient;
            _menuRepository = menuRepository;
            _logger = logger;
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Старт приложения");

            // 1. Получаем меню с сервера
            var menuResult = await _smsApiClient.GetMenuAsync(withPrice: true, cancellationToken);

            if (!menuResult.Success)
            {
                _logger.LogError("Ошибка при получении меню: {Error}", menuResult.ErrorMessage);
                Console.WriteLine($"Ошибка при получении меню: {menuResult.ErrorMessage}");
                return;
            }

            await _menuRepository.SaveMenuAsync(menuResult.Items, cancellationToken);
        }
    }
}
