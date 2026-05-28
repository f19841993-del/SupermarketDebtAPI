namespace SupermarketDebtAPI.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Debt { get; set; } = 0;
    }
}
