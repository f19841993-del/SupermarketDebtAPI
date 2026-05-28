namespace SupermarketDebtAPI.Repositories
{
    using SupermarketDebtAPI.Data;
    using SupermarketDebtAPI.Models;

    public class PurchaseRepository : GenericRepository<Purchase>, IPurchaseRepository
    {
        private readonly AppDbContext _context;

        public PurchaseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Purchase> GetPurchasesByCustomer(int customerId)
        {
            return _context.Purchases.Where(p => p.CustomerId == customerId).ToList();
        }
    }

}
