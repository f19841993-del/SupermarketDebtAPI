namespace SupermarketDebtAPI.Repositories
{
    using SupermarketDebtAPI.Data;
    using SupermarketDebtAPI.Models;

    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetProductsCheaperThan(decimal price)
        {
            return _context.Products.Where(p => p.Price < price).ToList();
        }
    }

}
