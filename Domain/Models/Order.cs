using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public List<OrderItem> Items { get; set; } = new();
    }
}
