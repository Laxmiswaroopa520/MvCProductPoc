using Microsoft.EntityFrameworkCore;

namespace TransientScopedSingleton.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Optional DbSet for demo purposes
        // public DbSet<Product> Products { get; set; }
    }
}
