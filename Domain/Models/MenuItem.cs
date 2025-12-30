using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class MenuItem
    {
        public string Id { get; set; } = string.Empty;
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsWeighted { get; set; }
        public string FullPath { get; set; } = string.Empty;

        public List<string> Barcodes { get; set; } = new();
    }
}
