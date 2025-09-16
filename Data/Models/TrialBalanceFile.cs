using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class TrialBalanceFile
    {
        public int Id { get; set; }
        public string BankName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Currency { get; set; }
        public DateTime LoadDate { get; set; }
        public virtual ICollection<BalanceEntry> BalanceEntries { get; set; } = new List<BalanceEntry>();
    }
}
