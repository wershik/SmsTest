using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Results
{
    public class GetMenuResult
    {
        /// <summary>
        /// Признак успешного выполнения запроса.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Сообщение об ошибке, если Success == false.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Список блюд из меню.
        /// Пустой список, если Success == false или меню пустое.
        /// </summary>
        public List<MenuItem> Items { get; set; } = new();
    }
}
