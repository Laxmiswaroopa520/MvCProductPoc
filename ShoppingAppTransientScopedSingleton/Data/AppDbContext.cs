//Scoped Service  DBContext is always scoped because :
// it tracks changes,avoids multi-threading issues; and also perfect for request-based operations.
using Microsoft.EntityFrameworkCore;
using ShoppingAppTransientScopedSingleton.Models;
using System.Collections.Generic;
namespace ShoppingAppTransientScopedSingleton.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories => Set<Category>();  // modern version of the above code both are same only        public DbSet<Product> Products { get; set; }

    }
}

/*DbSet<Product> represents the Products table in the database.

Set<Product>() is a method from DbContext that creates the DbSet for the Product model.
It means::"Whenever someone accesses Products, return Set<Product>()."
*/
