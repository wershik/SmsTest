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

        /// <summary>
        /// Относительный путь общего endpoint'а
        /// </summary>
        public string EndpointPath { get; set; } = "/";

        /// <summary>
        /// Если true — вместо реального HTTP-клиента будет использоваться фейковая реализация
        /// для локального тестирования
        /// </summary>
        public bool UseFake { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        public bool UseGrpc { get; set; } = false;

        /// <summary>
        /// gRPC адрес
        /// </summary>
        public string GrpcAddress { get; set; } = string.Empty;
    }
}
