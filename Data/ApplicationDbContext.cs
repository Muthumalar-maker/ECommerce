
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CATEGORY
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");

            entity.HasKey(e => e.CategoryId);

            entity.Property(e => e.CategoryId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.CategoryName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Description)
                  .HasMaxLength(300);

            entity.Property(e => e.IsActive)
                  .IsRequired();
        });

        // PRODUCT
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasKey(e => e.ProductId);

            entity.Property(e => e.ProductId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ProductName)
                  .HasMaxLength(150)
                  .IsRequired();

            entity.Property(e => e.Description)
                  .HasMaxLength(500);

            entity.Property(e => e.Price)
                  .HasPrecision(10, 2);

            entity.Property(e => e.StockQuantity)
                  .IsRequired();

            entity.Property(e => e.CategoryId)
                  .IsRequired();

            entity.Property(e => e.IsActive)
                  .IsRequired();

            entity.HasOne(e => e.Category)
                  .WithMany(e => e.Products)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // CUSTOMER
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");

            entity.HasKey(e => e.CustomerId);

            entity.Property(e => e.CustomerId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.FullName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Email)
                  .HasMaxLength(255)
                  .IsRequired();

            entity.Property(e => e.Phone)
                  .HasMaxLength(20);

            entity.Property(e => e.Address)
                  .HasMaxLength(300);

            entity.Property(e => e.RegisteredAt)
                  .IsRequired();

            entity.Property(e => e.IsActive)
                  .IsRequired();
        });

        // ORDER
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");

            entity.HasKey(e => e.OrderId);

            entity.Property(e => e.OrderId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.CustomerId)
                  .IsRequired();

            entity.Property(e => e.OrderDate)
                  .IsRequired();

            entity.Property(e => e.TotalAmount)
                  .HasPrecision(12, 2);

            entity.Property(e => e.OrderStatus)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.PaymentStatus)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.Orders)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ORDER ITEM
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");

            entity.HasKey(e => e.OrderItemId);

            entity.Property(e => e.OrderItemId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.OrderId)
                  .IsRequired();

            entity.Property(e => e.ProductId)
                  .IsRequired();

            entity.Property(e => e.Quantity)
                  .IsRequired();

            entity.Property(e => e.UnitPrice)
                  .HasPrecision(10, 2);

            entity.Property(e => e.Subtotal)
      .HasPrecision(12, 2)
      .HasComputedColumnSql(
          "CONVERT(decimal(12,2), [Quantity] * [UnitPrice])",
          stored: true);

            entity.HasOne(e => e.Order)
                  .WithMany(e => e.OrderItems)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.Product)
                  .WithMany(e => e.OrderItems)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // PAYMENT
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");

            entity.HasKey(e => e.PaymentId);

            entity.Property(e => e.PaymentId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.OrderId)
                  .IsRequired();

            entity.Property(e => e.Amount)
                  .HasPrecision(12, 2)
                  .IsRequired();

            entity.Property(e => e.PaymentMethod)
                  .HasMaxLength(30)
                  .IsRequired();

            entity.Property(e => e.PaymentStatus)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.TransactionReference)
                  .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                  .IsRequired();

            entity.HasOne(e => e.Order)
                  .WithOne(e => e.Payment)
                  .HasForeignKey<Payment>(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // AUDIT LOG
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");

            entity.HasKey(e => e.AuditId);

            entity.Property(e => e.AuditId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.EntityName)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.EntityId)
                  .IsRequired();

            entity.Property(e => e.Action)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.Details)
                  .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                  .IsRequired();
        });



        // CART
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.ToTable("Carts");

            entity.HasKey(e => e.CartId);

            entity.Property(e => e.CartId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.UserId)
                  .IsRequired();

            entity.Property(e => e.CreatedAt)
                  .IsRequired();

            entity.HasOne(e => e.User)
                  .WithOne(e => e.Cart)
                  .HasForeignKey<Cart>(e => e.UserId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.UserId)
                  .IsUnique();
        });

        // CART ITEM
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(e => e.CartItemId);

            entity.Property(e => e.CartItemId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.CartId)
                  .IsRequired();

            entity.Property(e => e.ProductId)
                  .IsRequired();

            entity.Property(e => e.Quantity)
                  .IsRequired();

            entity.HasOne(e => e.Cart)
                  .WithMany(e => e.CartItems)
                  .HasForeignKey(e => e.CartId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                  .WithMany(e => e.CartItems)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.NoAction);

            // Prevent duplicate products in the same cart
            entity.HasIndex(e => new { e.CartId, e.ProductId })
                  .IsUnique();

            entity.HasIndex(e => e.ProductId);
        });

        // PRODUCT SEARCH INDEXES
        modelBuilder.Entity<Product>()
            .HasIndex(e => e.ProductName);

        modelBuilder.Entity<Product>()
            .HasIndex(e => e.CategoryId);

        modelBuilder.Entity<Product>()
            .HasIndex(e => e.Price);

        // USER
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Email)
                  .HasMaxLength(255)
                  .IsRequired();

            entity.HasIndex(e => e.Email)
                  .IsUnique();

            entity.Property(e => e.PasswordHash)
                  .HasMaxLength(255)
                  .IsRequired();

            entity.Property(e => e.Role)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.IsActive)
                  .IsRequired();

            entity.Property(e => e.CreatedAt)
                  .IsRequired();

            entity.HasOne<Customer>()
                  .WithMany()
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // INVENTORY
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("Inventory");

            entity.HasKey(e => e.InventoryId);

            entity.Property(e => e.InventoryId)
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.ProductId)
                  .IsRequired();

            entity.Property(e => e.AvailableStock)
                  .IsRequired();

            entity.Property(e => e.ReorderLevel)
                  .IsRequired();

            entity.Property(e => e.LastUpdated)
                  .IsRequired();

            entity.HasOne(e => e.Product)
                  .WithOne(e => e.Inventory)
                  .HasForeignKey<Inventory>(e => e.ProductId)
                  .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
