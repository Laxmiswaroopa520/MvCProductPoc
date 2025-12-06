namespace ProductViewModelExample.Data
{
    using Microsoft.EntityFrameworkCore;
    using ProductViewModelExample.Models;
    using System.Collections.Generic;
    using System.Reflection.Emit;

   
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options) { }

            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }

            // Optional: seed some categories
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Category>().HasData(
                    new Category { Id = 1, Name = "Electronics" },
                    new Category { Id = 2, Name = "Clothing" },
                    new Category { Id = 3, Name = "Books" }
                );
            }
        }
    }

