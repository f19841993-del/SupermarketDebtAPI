namespace SupermarketDebtAPI.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string AvailabilityStatus { get; set; } // "In Stock", "Out of Stock"
    }

}
