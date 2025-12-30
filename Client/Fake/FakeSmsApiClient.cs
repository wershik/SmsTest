using Client.Abstractions;
using Domain.Models;
using Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Fake
{
    /// <summary>
    /// Фейковая реализация ISmsApiClient для локального тестирования без реального сервера.
    /// Возвращает заранее заданное меню и успешную отправку заказа.
    /// </summary>
    public class FakeSmsApiClient : ISmsApiClient
    {
        public Task<GetMenuResult> GetMenuAsync(bool withPrice, CancellationToken cancellationToken = default)
        {
            var items = new List<MenuItem>
        {
            new()
            {
                Id = "5979224",
                Article = "A1004292",
                Name = "Каша гречневая",
                Price = withPrice ? 50m : 0m,
                IsWeighted = false,
                FullPath = "ПРОИЗВОДСТВО\\Гарниры",
                Barcodes = new List<string> { "4601234567890" }
            },
            new()
            {
                Id = "5979225",
                Article = "A1004293",
                Name = "Каша рисовая",
                Price = withPrice ? 55m : 0m,
                IsWeighted = false,
                FullPath = "ПРОИЗВОДСТВО\\Гарниры",
                Barcodes = new List<string> { "4601234567891" }
            }
        };

            var result = new GetMenuResult
            {
                Success = true,
                Items = items
            };

            return Task.FromResult(result);
        }

        public Task<SendOrderResult> SendOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            // Здесь можно добавить любую проверку/логирование
            var result = new SendOrderResult
            {
                Success = true
            };

            return Task.FromResult(result);
        }
    }
}
