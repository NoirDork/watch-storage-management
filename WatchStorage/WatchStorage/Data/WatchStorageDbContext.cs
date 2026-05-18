using Microsoft.EntityFrameworkCore;
using WatchStorage.Models;

namespace WatchStorage.Data;

public class WatchStorageDbContext : DbContext
{
    public WatchStorageDbContext(DbContextOptions<WatchStorageDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(x => x.CustomerId);
            entity.Property(x => x.CustomerId).HasColumnName("CustomerId");
            entity.Property(x => x.CustomerCode).HasColumnName("CustomerCode").IsRequired().HasMaxLength(50);
            entity.Property(x => x.FullName).HasColumnName("FullName").HasMaxLength(200);
            entity.Property(x => x.Phone).HasColumnName("Phone").HasMaxLength(20);
            entity.Property(x => x.AddressLine).HasColumnName("AddressLine").HasMaxLength(255);
            entity.Property(x => x.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt");
            entity.HasIndex(x => x.CustomerCode).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(x => x.ProductId);
            entity.Property(x => x.ProductId).HasColumnName("ProductId");
            entity.Property(x => x.ProductCode).HasColumnName("ProductCode").IsRequired().HasMaxLength(50);
            entity.Property(x => x.ProductName).HasColumnName("ProductName").HasMaxLength(200);
            entity.Property(x => x.Unit).HasColumnName("Unit").HasMaxLength(20);
            entity.Property(x => x.UnitPrice).HasColumnName("UnitPrice").HasPrecision(18, 2);
            entity.Property(x => x.StockQuantity).HasColumnName("StockQuantity");
            entity.Property(x => x.IsActive).HasColumnName("IsActive").HasDefaultValue(true);
            entity.Property(x => x.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt");
            entity.HasIndex(x => x.ProductCode).IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders", t => t.UseSqlOutputClause(false));
            entity.HasKey(x => x.OrderId);
            entity.Property(x => x.OrderId).HasColumnName("OrderId");
            entity.Property(x => x.OrderCode).HasColumnName("OrderCode").IsRequired().HasMaxLength(50);
            entity.Property(x => x.CustomerId).HasColumnName("CustomerId");
            entity.Property(x => x.OrderDate).HasColumnName("OrderDate");
            entity.Property(x => x.Note).HasColumnName("Note").HasMaxLength(500);
            entity.Property(x => x.TotalAmount).HasColumnName("TotalAmount").HasPrecision(18, 2).ValueGeneratedOnAddOrUpdate();
            entity.Property(x => x.OrderStatus).HasColumnName("OrderStatus").IsRequired().HasMaxLength(20).HasConversion<string>().HasDefaultValue(OrderStatus.Pending);
            entity.Property(x => x.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(x => x.UpdatedAt).HasColumnName("UpdatedAt");
            entity.HasIndex(x => x.OrderCode).IsUnique();
            entity.HasOne(x => x.Customer)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems", t => t.UseSqlOutputClause(false));
            entity.HasKey(x => x.OrderItemId);
            entity.Property(x => x.OrderItemId).HasColumnName("OrderItemId");
            entity.Property(x => x.OrderId).HasColumnName("OrderId");
            entity.Property(x => x.ProductId).HasColumnName("ProductId");
            entity.Property(x => x.Quantity).HasColumnName("Quantity");
            entity.Property(x => x.UnitPrice).HasColumnName("UnitPrice").HasPrecision(18, 2);
            entity.Property(x => x.LineTotal).HasColumnName("LineTotal").HasPrecision(18, 2).ValueGeneratedOnAddOrUpdate();
            entity.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Product)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
