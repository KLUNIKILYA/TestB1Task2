namespace TestTask2.Models
{
    public class ReportRowViewModel
    {
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public decimal OpeningBalanceActive { get; set; }
        public decimal OpeningBalancePassive { get; set; }
        public decimal TurnoverDebit { get; set; }
        public decimal TurnoverCredit { get; set; }
        public decimal ClosingBalanceActive { get; set; }
        public decimal ClosingBalancePassive { get; set; }
        public bool IsClass { get; set; }
        public bool IsSummary { get; set; }
    }
}
