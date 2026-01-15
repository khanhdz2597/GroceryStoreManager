using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManager.Entities.Models
{
    public class PurchaseInvoice
    {
        public int PurchaseInvoiceId { get; set; }

        public DateTime PurchasedAt { get; set; } = DateTime.Now;

        public int SupplierId { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
