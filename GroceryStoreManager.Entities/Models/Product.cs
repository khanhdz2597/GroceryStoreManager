using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManager.Entities.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string Sku { get; set; } = "";

        public string ProductName { get; set; } = "";

        public string Unit { get; set; } = "";

        public decimal PurchasePrice { get; set; }

        public decimal SalePrice { get; set; }

        public int StockQty { get; set; }

        public int ReorderLevel { get; set; }

        public int SupplierId { get; set; }

        public Supplier? Supplier { get; set; }
    }
}
