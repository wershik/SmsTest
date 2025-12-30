using Client.Abstractions;
using Client.Configurations;
using Client.Https.Contracts;
using Domain.Models;
using Domain.Results;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Client.Https
{
    /// <summary>
    /// Реализация ISmsApiClient on HTTP + Basic Auth.
    /// </summary>
    public class HttpSmsApiClient : ISmsApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;
        private readonly SmsApiOptions _options;

        public HttpSmsApiClient(HttpClient httpClient, IOptions<SmsApiOptions> options)
        {
            _httpClient = httpClient;
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

            if (!string.IsNullOrWhiteSpace(_options.BaseUrl))
            {
                _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            }

            if (_options.TimeoutSeconds > 0)
            {
                _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
            }

            ConfigureAuthorizationHeader();
        }

        private void ConfigureAuthorizationHeader()
        {
            // Basic Auth: base64("user:password")
            if (string.IsNullOrWhiteSpace(_options.UserName) ||
                string.IsNullOrWhiteSpace(_options.Password))
            {
                return;
            }

            var raw = $"{_options.UserName}:{_options.Password}";
            var bytes = Encoding.UTF8.GetBytes(raw);
            var token = Convert.ToBase64String(bytes);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", token);
        }

        public async Task<GetMenuResult> GetMenuAsync(
            bool withPrice,
            CancellationToken cancellationToken = default)
        {
            var requestPayload = new SmsRequest<GetMenuCommandParameters>
            {
                Command = "GetMenu",
                CommandParameters = new GetMenuCommandParameters
                {
                    WithPrice = withPrice
                }
            };

            var json = JsonSerializer.Serialize(requestPayload, JsonOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                GetEndpointPath())
            {
                Content = content
            };

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) при получении меню"
                };
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            SmsResponse<GetMenuResponseData>? apiResponse;
            try
            {
                apiResponse = await JsonSerializer.DeserializeAsync<SmsResponse<GetMenuResponseData>>(
                    stream,
                    JsonOptions,
                    cancellationToken);
            }
            catch (JsonException ex)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = $"Ошибка парсинга ответа сервера при получении меню: {ex.Message}"
                };
            }

            if (apiResponse is null)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = "Пустой ответ сервера при получении меню"
                };
            }

            if (!apiResponse.Success)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = apiResponse.ErrorMessage ?? "Сервер вернул ошибку при получении меню"
                };
            }

            if (apiResponse.Data is null)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = "Сервер вернул успешный ответ без данных меню"
                };
            }

            var items = apiResponse.Data.MenuItems
                .Select(MapMenuItem)
                .ToList();

            return new GetMenuResult
            {
                Success = true,
                Items = items
            };
        }


        private static MenuItem MapMenuItem(MenuItemDto dto) => new()
        {
            Id = dto.Id,
            Article = dto.Article,
            Name = dto.Name,
            Price = dto.Price,
            IsWeighted = dto.IsWeighted,
            FullPath = dto.FullPath,
            Barcodes = dto.Barcodes.ToList()
        };

        public async Task<SendOrderResult> SendOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            var parameters = new SendOrderCommandParameters
            {
                OrderId = order.Id,
                Items = order.Items
                    .Select(i => new SendOrderItemDto
                    {
                        Id = i.Id,
                        Quantity = i.Quantity
                    })
                    .ToList()
            };

            var requestPayload = new SmsRequest<SendOrderCommandParameters>
            {
                Command = "SendOrder",
                CommandParameters = parameters
            };

            var json = JsonSerializer.Serialize(requestPayload, JsonOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                GetEndpointPath())
            {
                Content = content
            };

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) при отправке заказа"
                };
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            SmsResponse<object?>? apiResponse;
            try
            {
                apiResponse = await JsonSerializer.DeserializeAsync<SmsResponse<object?>>(
                    stream,
                    JsonOptions,
                    cancellationToken);
            }
            catch (JsonException ex)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = $"Ошибка парсинга ответа сервера при отправке заказа: {ex.Message}"
                };
            }

            if (apiResponse is null)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = "Пустой ответ сервера при отправке заказа"
                };
            }

            if (!apiResponse.Success)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = apiResponse.ErrorMessage ?? "Сервер вернул ошибку при отправке заказа"
                };
            }

            return new SendOrderResult
            {
                Success = true
            };
        }

        private string GetEndpointPath()
        {
            // нормализуем
            var path = _options.EndpointPath?.Trim() ?? "/";

            if (string.IsNullOrEmpty(path))
                return "/";

            return path;
        }
    }
}
