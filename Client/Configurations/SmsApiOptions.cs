using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Configurations
{
    public class SmsApiOptions
    {
        /// <summary>
        /// Базовый URL.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Логин для Basic-авторизации.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Пароль для Basic-авторизации.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Таймаут запросов в секундах.
        /// </summary>
        public int TimeoutSeconds { get; set; } = 5;
    }
}
