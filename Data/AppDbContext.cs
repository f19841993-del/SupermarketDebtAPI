using Microsoft.EntityFrameworkCore;
using SupermarketDebtAPI.Models;
using System.Collections.Generic;
namespace SupermarketDebtAPI.Data
{
   

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
    }

}
