using Microsoft.EntityFrameworkCore;
using System.Linq;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ContactModel> Contacts { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        public override int SaveChanges()
        {
            // TAKE A SNAPSHOT → FIXES THE EXCEPTION
            var entries = ChangeTracker
                .Entries()
                .Where(e => !(e.Entity is AuditLog))
                .ToList();   // IMPORTANT FIX

            foreach (var entry in entries)
            {
                // CREATE AUDIT ENTRY
                var log = new AuditLog
                {
                    Action = entry.State.ToString(),
                    EntityName = entry.Entity.GetType().Name,
                    Timestamp = DateTime.Now
                };

                // ADD TO AUDIT LOG TABLE
                base.Add(log);  // use base.Add to avoid modifying Entry collection
            }

            return base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}

