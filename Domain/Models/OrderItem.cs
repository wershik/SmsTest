using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class OrderItem
    {
        public string MenuItemId { get; set; } = string.Empty; // can be - record MenuItemId(string Value);

        public decimal Quantity { get; set; }
    }
}
