using SupermarketDebtAPI.Models;
using SupermarketDebtAPI.Repositories;
using SupermarketDebtAPI.ViewModels;

namespace SupermarketDebtAPI.Mappings
{
    public static class CustomerPurchasesMapping
    {
        public static CustomerPurchasesViewModel ToViewModel(Customer customer, IEnumerable<Purchase> purchases, IProductRepository productRepo)
        {
            var purchaseVMs = purchases.Select(p =>
            {
                var product = productRepo.GetById(p.ProductId);
                return product != null ? PurchaseMapping.ToViewModel(p, product) : null;
            }).Where(p => p != null);

            return new CustomerPurchasesViewModel
            {
                CustomerName = customer.Name,
                Debt = customer.Debt,
                Purchases = purchaseVMs
            };
        }
    }
}
