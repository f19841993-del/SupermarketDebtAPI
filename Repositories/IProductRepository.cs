namespace SupermarketDebtAPI.Repositories
{
    using SupermarketDebtAPI.Models;

    public interface IProductRepository : IGenericRepository<Product>
    {
        // دوال إضافية خاصة بالمنتجات
        IEnumerable<Product> GetProductsCheaperThan(decimal price);
    }

}
