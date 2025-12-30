using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvVars.WpfApp.Models
{
    public class EnvironmentVariableModel
    {
        /// <summary>
        /// Название
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Текущее значение переменной среды
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Комментарий пользователя (НЕ пишется в Environment)
        /// </summary>
        public string? Comment { get; set; }
    }
}
