using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ContactManagementSystem.Repository.Models
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Contacts table
        public DbSet<Contact> Contact { get; set; }
        public DbSet<AuditEvent> AuditEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

             modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(c => c.Email);

                entity.Property(c => c.Name)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(c => c.Email)
                      .HasMaxLength(450)
                      .IsRequired();

                entity.Property(c => c.Phone)
                      .HasMaxLength(15);

                entity.Property(c => c.Address)
                      .HasMaxLength(200);
            });        
        }
    }
}
