using ECom_API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECom_API.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product"); // Table name mapping

                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.ProductName)
                      .HasColumnName("ProductName")
                      .HasMaxLength(250);

                entity.Property(e => e.ProductDescription)
                      .HasColumnName("ProductDescription")
                      .HasMaxLength(500);

                entity.Property(e => e.Amount)
                      .HasColumnName("Amount");

                entity.Property(e => e.CreatedId)
                      .HasColumnName("CreatedId");

                entity.Property(e => e.CreatedDate)
                      .HasColumnName("CreatedDate");

                entity.Property(e => e.UpdatedId)
                      .HasColumnName("UpdatedId");

                entity.Property(e => e.UpdatedDate)
                      .HasColumnName("UpdatedDate");
            });


            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("OrderDetail"); // Table name mapping

                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.OrderRef)
                      .HasColumnName("OrderRef")
                      .HasMaxLength(250);

                entity.Property(e => e.ProductId)
                      .HasColumnName("ProductId");

                entity.Property(e => e.CustomerId)
                      .HasColumnName("CustomerId");

                entity.Property(e => e.CreatedId)
                      .HasColumnName("CreatedId");

                entity.Property(e => e.CreatedDate)
                      .HasColumnName("CreatedDate");

                entity.Property(e => e.UpdatedId)
                      .HasColumnName("UpdatedId");

                entity.Property(e => e.UpdatedDate)
                      .HasColumnName("UpdatedDate");

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
            });
        }
    }
}
