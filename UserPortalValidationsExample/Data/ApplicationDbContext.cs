//EF Core DB Context(2)
namespace UserPortalValidationsExample.Data
{
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using UserPortalValidationsExample.Models;


    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }

        public override int SaveChanges()
        {
           foreach (var entry in ChangeTracker.Entries<User>())
           {
               if (entry.State == EntityState.Modified)
               {
                   entry.Entity.UpdatedAt = DateTime.Now;
              }
           }

            return base.SaveChanges();
        }
    }
}