namespace TestTask2.Models
{
    public class ReportViewModel
    {
        public string BankName {  get; set; }
        public string Period {  get; set; }
        public List<ReportRowViewModel> Rows { get; set; } = new List<ReportRowViewModel>();
    }
}
