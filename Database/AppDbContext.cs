using Lumel_Backend.Model;
using Microsoft.EntityFrameworkCore;

namespace Lumel_Backend.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<RawData> RawData { get; set; }

    }
}
