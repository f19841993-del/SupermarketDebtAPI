namespace SupermarketDebtAPI.ViewModels
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Debt { get; set; }
        public string DebtStatus { get; set; } // "Paid", "Low", "High"
    }
}
