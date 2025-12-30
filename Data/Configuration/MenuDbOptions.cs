using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Configuration
{
    public class MenuDbOptions
    {
        /// <summary>
        /// Строка подключения к БД с таблицей блюд
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Если true — используется in-memory реализация репозитория (для тестов).
        /// Если false — используется PostgreSQL.
        /// В дальнейшем есть разные возможности по расширению, но пока что так
        /// </summary>
        public bool UsePostgre { get; set; } = true;
    }
}
