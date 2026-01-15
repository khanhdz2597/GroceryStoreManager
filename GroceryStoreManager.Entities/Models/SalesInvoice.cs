using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManager.Entities.Models
{
    public class SalesInvoice
    {
        public int SalesInvoiceId { get; set; }

        public DateTime SoldAt { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }
    }
}
