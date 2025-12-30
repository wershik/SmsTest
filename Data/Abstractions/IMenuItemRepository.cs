using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Abstractions
{
    public interface IMenuItemRepository
    {
        /// <summary>
        /// Сохранить (перезаписать) список блюд меню.
        /// </summary>
        Task SaveMenuAsync(IEnumerable<MenuItem> items, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить все блюда меню.
        /// </summary>
        Task<IReadOnlyList<MenuItem>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получить блюдо по Id (код блюда в API).
        /// </summary>
        Task<MenuItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    }
}
