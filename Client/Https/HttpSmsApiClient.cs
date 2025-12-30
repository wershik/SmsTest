using Client.Abstractions;
using Client.Configurations;
using Domain.Models;
using Domain.Results;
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

        public HttpSmsApiClient(HttpClient httpClient, SmsApiOptions options)
        {
            _httpClient = httpClient;
            _options = options ?? throw new ArgumentNullException(nameof(options));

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
            /// TODO: replace path and request body with real ones

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"menu?withPrice={withPrice.ToString().ToLowerInvariant()}");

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

            // Assume that the server returns JSON, which is mapped to GetMenuResult

            var result = await JsonSerializer.DeserializeAsync<GetMenuResult>(
                stream,
                JsonOptions,
                cancellationToken);

            if (result is null)
            {
                return new GetMenuResult
                {
                    Success = false,
                    ErrorMessage = "Не удалось разобрать ответ сервера при получении меню"
                };
            }

            return result;
        }

        public async Task<SendOrderResult> SendOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            // TODO: Replace path and JSON format with exact schema from the spec

            var json = JsonSerializer.Serialize(order, JsonOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync(
                "order",
                content,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) при отправке заказа"
                };
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            var result = await JsonSerializer.DeserializeAsync<SendOrderResult>(
                stream,
                JsonOptions,
                cancellationToken);

            if (result is null)
            {
                return new SendOrderResult
                {
                    Success = false,
                    ErrorMessage = "Не удалось разобрать ответ сервера при отправке заказа"
                };
            }

            return result;
        }
    }
}
