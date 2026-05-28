using SupermarketDebtAPI.Models;

namespace SupermarketDebtAPI.Repositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        // تقدر تضيف دوال خاصة بالـ Customer هنا
        IEnumerable<Customer> GetCustomersWithDebtGreaterThan(decimal amount);
    }

}
