using SupermarketDebtAPI.Data;
using SupermarketDebtAPI.Models;

namespace SupermarketDebtAPI.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Customer> GetCustomersWithDebtGreaterThan(decimal amount)
        {
            return _context.Customers.Where(c => c.Debt > amount).ToList();
        }
    }

}
