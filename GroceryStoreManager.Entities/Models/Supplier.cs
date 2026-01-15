using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManager.Entities.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string Address { get; set; } = "";

        public List<Product> Products { get; set; } = new();
    }
}
