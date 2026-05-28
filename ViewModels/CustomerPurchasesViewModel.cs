namespace SupermarketDebtAPI.ViewModels
{
    public class CustomerPurchasesViewModel
    {
        public string CustomerName { get; set; }
        public decimal Debt { get; set; }
        public IEnumerable<PurchaseViewModel> Purchases { get; set; }
    }
}
