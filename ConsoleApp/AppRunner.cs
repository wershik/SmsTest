using Client.Abstractions;
using Data.Abstractions;
using Domain.Models;
using Microsoft.Extensions.Logging;
using System.Globalization;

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

            // 1. Получаем меню
            var menuResult = await _smsApiClient.GetMenuAsync(withPrice: true, cancellationToken);

            if (!menuResult.Success)
            {
                _logger.LogError("Ошибка при получении меню: {Error}", menuResult.ErrorMessage);
                Console.WriteLine($"Ошибка при получении меню: {menuResult.ErrorMessage}");
                return;
            }

            // Сохраняем меню в репозиторий
            await _menuRepository.SaveMenuAsync(menuResult.Items, cancellationToken);

            // Выводим список блюд в консоль
            PrintMenu(menuResult.Items);

            // Считываем и валидируем заказ
            var order = await ReadOrderFromConsoleAsync(cancellationToken);
            if (order is null)
            {
                // Пользователь отказался - выходим
                _logger.LogInformation("Заказ не был введён. Завершение работы.");
                return;
            }

            // Отправляем заказ на сервер
            _logger.LogInformation("Отправка заказа {OrderId} на сервер", order.Id);

            var sendResult = await _smsApiClient.SendOrderAsync(order, cancellationToken);

            if (!sendResult.Success)
            {
                _logger.LogError("Ошибка при отправке заказа: {Error}", sendResult.ErrorMessage);
                Console.WriteLine($"Ошибка при отправке заказа: {sendResult.ErrorMessage}");
                return;
            }

            _logger.LogInformation("Заказ {OrderId} успешно отправлен", order.Id);
            Console.WriteLine("Заказ успешно отправлен. УСПЕХ.");
        }

        private static void PrintMenu(IEnumerable<MenuItem> items)
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("===========================================");
            Console.WriteLine("Название\t\tКод\t\tЦена");

            foreach (var item in items)
            {
                Console.WriteLine("{0}\t\t{1}\t\t{2:F2}",
                    item.Name,
                    item.Id,
                    item.Price);
            }

            Console.WriteLine("===========================================");
            Console.WriteLine();
        }

        /// <summary>
        /// Читает заказ из консоли в формате "Код1:Кол-во1;Код2:Кол-во2;..."
        /// и валидирует его относительно текущего меню
        /// </summary>
        private async Task<Order?> ReadOrderFromConsoleAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                Console.WriteLine("Введите заказ в формате \"Код1:Количество1;Код2:Количество2;...\"");
                Console.WriteLine("Пример: 5979224:1;5979225:0.5");
                Console.Write("Заказ: ");

                var line = Console.ReadLine();

                if (line is null)
                {
                    // EOF / Ctrl+Z / что-то подобное
                    return null;
                }

                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Строка пуста. Повторите ввод.");
                    continue;
                }

                var parseResult = await TryParseOrderAsync(line, cancellationToken);

                if (!parseResult.Success)
                {
                    Console.WriteLine($"Ошибка в заказе: {parseResult.ErrorMessage}");
                    Console.WriteLine("Попробуйте ещё раз.\n");
                    continue;
                }

                return parseResult.Order;
            }
        }

        private async Task<(bool Success, string? ErrorMessage, Order? Order)>
            TryParseOrderAsync(string input, CancellationToken cancellationToken)
        {
            // Получаем актуальное меню из репозитория
            var menuItems = await _menuRepository.GetAllAsync(cancellationToken);
            var menuById = menuItems.ToDictionary(m => m.Id, StringComparer.OrdinalIgnoreCase);

            var items = new List<OrderItem>();

            // Разбиваем строку по ';'
            var parts = input.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length == 0)
            {
                return (false, "Не найдено ни одной позиции в заказе.", null);
            }

            foreach (var part in parts)
            {
                // Ожидаем формат "Код:Количество"
                var pair = part.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (pair.Length != 2)
                {
                    return (false, $"Некорректный фрагмент \"{part}\". Ожидался формат \"Код:Количество\".", null);
                }

                var id = pair[0];
                var quantityText = pair[1];

                if (!menuById.TryGetValue(id, out var menuItem))
                {
                    return (false, $"Блюдо с кодом \"{id}\" не найдено в меню.", null);
                }

                if (!decimal.TryParse(quantityText, NumberStyles.Number, CultureInfo.InvariantCulture, out var quantity))
                {
                    return (false, $"Не удалось разобрать количество \"{quantityText}\" для позиции с кодом \"{id}\". Используйте точку как разделитель.", null);
                }

                if (quantity <= 0)
                {
                    return (false, $"Количество для позиции с кодом \"{id}\" должно быть больше нуля.", null);
                }

                items.Add(new OrderItem
                {
                    Id = menuItem.Id,
                    Quantity = quantity
                });
            }

            if (items.Count == 0)
            {
                return (false, "После разбора заказа не осталось ни одной позиции.", null);
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                Items = items
            };

            return (true, null, order);
        }
    }
}
