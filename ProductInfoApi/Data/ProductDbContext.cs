 using global::ProductInfoApi.Models;
 using Microsoft.EntityFrameworkCore;
 using ProductInfoApi.Models;

    namespace ProductInfoApi.Data
    {
        public class ProductDbContext : DbContext
        {
            public ProductDbContext(DbContextOptions<ProductDbContext> options)
                : base(options)
            {
            }

            public DbSet<Product> Products { get; set; }
        }
    }

// This connects your model to SQL Server.  (DB Context Class)