namespace SupermarketDebtAPI.Repositories
{
    using SupermarketDebtAPI.Models;

    public interface IPurchaseRepository : IGenericRepository<Purchase>
    {
        // دوال إضافية خاصة بالمشتريات
        IEnumerable<Purchase> GetPurchasesByCustomer(int customerId);
    }

}
