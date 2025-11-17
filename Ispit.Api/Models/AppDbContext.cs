using Microsoft.EntityFrameworkCore;

namespace Ispit.APi.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<ShoppingItem> ShoppingItems { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShoppingItem>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            base.OnModelCreating(modelBuilder);
        }
    }
}
