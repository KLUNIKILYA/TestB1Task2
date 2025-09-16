using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } 
        public string AccountName { get; set; } 
        public int? ParentId { get; set; } 
        public virtual Account Parent { get; set; }
        public bool IsSummary { get; set; }
        public virtual ICollection<BalanceEntry> BalanceEntries { get; set; }

    }
}
