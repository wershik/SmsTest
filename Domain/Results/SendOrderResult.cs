using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Results
{
    public class SendOrderResult
    {
        /// <summary>
        /// Признак успешной отправки заказа.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Сообщение об ошибке, если Success == false.
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}
