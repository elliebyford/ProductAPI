using Microsoft.EntityFrameworkCore;
using ProductDataAPI.Models;

namespace ProductDataAPI.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Manufacturer> Manufacturer { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
