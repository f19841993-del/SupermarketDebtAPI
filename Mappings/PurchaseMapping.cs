namespace SupermarketDebtAPI.Mappings
{ 
using SupermarketDebtAPI.Models;
using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.ViewModels;

public static class PurchaseMapping
{
    // Model → DTO
    public static PurchaseDto ToDto(Purchase purchase)
    {
        return new PurchaseDto
        {
            //CustomerId = purchase.CustomerId,
            ProductId = purchase.ProductId,
            Quantity = purchase.Quantity
        };
    }

        // Model → ViewModel
        public static PurchaseViewModel ToViewModel(Purchase purchase, Product product)
        {
            return new PurchaseViewModel
            {
                ProductName = product.Name,
                Quantity = purchase.Quantity,
                TotalPrice = purchase.TotalPrice,
                PurchaseStatus = purchase.TotalPrice > 0 ? "Success" : "Failed"
            };
        }

    }
}