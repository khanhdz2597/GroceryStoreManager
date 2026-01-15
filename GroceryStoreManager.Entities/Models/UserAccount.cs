using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManager.Entities.Models
{
    public class UserAccount
    {
        public int UserAccountId { get; set; }

        public string Username { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public string Role { get; set; } = "";

        public bool IsActive { get; set; }
    }
}
