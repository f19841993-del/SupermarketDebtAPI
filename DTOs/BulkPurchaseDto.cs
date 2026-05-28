namespace SupermarketDebtAPI.DTOs
{
    public class BulkPurchaseDto
    {
        public int CustomerId { get; set; }
        public List<PurchaseDto> Purchases { get; set; }
    }

}
