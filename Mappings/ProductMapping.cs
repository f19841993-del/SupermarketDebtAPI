namespace SupermarketDebtAPI.Mappings
{
    using SupermarketDebtAPI.Models;
    using SupermarketDebtAPI.DTOs;
    using SupermarketDebtAPI.ViewModels;

    public static class ProductMapping
    {
        // Model → DTO
        public static ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Name = product.Name,
                Price = product.Price
            };
        }

        // Model → ViewModel (إذا تحتاج عرض إضافي)
        public static ProductViewModel ToViewModel(Product product)
        {
            string status = product.Price == 0 ? "Free" : "Available";

            return new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                AvailabilityStatus = status
            };
        }
    }
}
