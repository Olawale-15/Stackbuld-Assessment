using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Model;

namespace ProductManagement.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(b =>
            {
                b.HasKey(p => p.Id);
                b.Property(p => p.Name).IsRequired().HasMaxLength(200);
                b.Property(p => p.Price).HasColumnType("decimal(18,2)");
                b.Property(p => p.RowVersion).IsRowVersion();
            });


            modelBuilder.Entity<Order>(b =>
            {
                b.HasKey(o => o.Id);
                b.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                b.OwnsMany(typeof(OrderItem), "Items");
            });


            base.OnModelCreating(modelBuilder);
        }
    }
}
