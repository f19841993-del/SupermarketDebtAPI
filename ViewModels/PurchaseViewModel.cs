namespace SupermarketDebtAPI.ViewModels
{
    public class PurchaseViewModel
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string PurchaseStatus { get; set; } // "Success", "Failed"
    }
}
