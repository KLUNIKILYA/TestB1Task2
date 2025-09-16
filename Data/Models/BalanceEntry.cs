using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{

    public class BalanceEntry
    {
        public int Id { get; set; }
        public int TrialBalanceFileId { get; set; }
        public virtual TrialBalanceFile TrialBalanceFile { get; set; }
        public int AccountId { get; set; }
        public virtual Account Account { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal OpeningBalanceActive { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal OpeningBalancePassive { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TurnoverDebit { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TurnoverCredit { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ClosingBalanceActive { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ClosingBalancePassive { get; set; }
    }
}
