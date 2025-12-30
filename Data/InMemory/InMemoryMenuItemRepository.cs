using Data.Abstractions;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.InMemory
{
    public class InMemoryMenuItemRepository : IMenuItemRepository
    {
        private readonly List<MenuItem> _items = new();

        public Task SaveMenuAsync(IEnumerable<MenuItem> items, CancellationToken cancellationToken = default)
        {
            _items.Clear();
            _items.AddRange(items);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<MenuItem>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<MenuItem> snapshot = _items.ToList();
            return Task.FromResult(snapshot);
        }

        public Task<MenuItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(item);
        }
    }
}
