using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Https.Contracts
{

    ///TODO: можно будет разбить на разные контракты
    
    
    /// <summary>
    /// Базовая форма HTTP-запроса к SMS API
    /// </summary>
    internal class SmsRequest<TParameters>
    {
        public string Command { get; set; } = string.Empty;
        public TParameters CommandParameters { get; set; } = default!;
    }

    /// <summary>
    /// Базовая форма HTTP-ответа от SMS API
    /// </summary>
    internal class SmsResponse<TData>
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public TData? Data { get; set; }
    }



    /// <summary>
    /// Параметры команды получения меню
    /// </summary>
    internal class GetMenuCommandParameters
    {
        public bool WithPrice { get; set; }
    }

    /// <summary>
    /// Данные ответа для команды GetMenu
    /// </summary>
    internal class GetMenuResponseData
    {
        public List<MenuItemDto> MenuItems { get; set; } = new();
    }

    /// <summary>
    /// DTO блюда в ответе HTTP.
    /// Выделено отдельно от Domain.Models.MenuItem
    /// </summary>
    internal class MenuItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsWeighted { get; set; }
        public string FullPath { get; set; } = string.Empty;
        public List<string> Barcodes { get; set; } = new();
    }

    /// <summary>
    /// Параметры команды отправки заказа
    /// </summary>
    internal class SendOrderCommandParameters
    {
        public Guid OrderId { get; set; }
        public List<SendOrderItemDto> Items { get; set; } = new();
    }

    /// <summary>
    /// Параметры команды отправки составляющих заказа
    /// </summary>
    internal class SendOrderItemDto
    {
        public string Id { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
    }
}
