using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Models;

namespace EcommerceAPI.Data
{
    public class EcommerceDbContext : DbContext
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<OrderCoupon> OrderCoupons { get; set; }
        public DbSet<Shipping> Shippings { get; set; }
        public DbSet<Return> Returns { get; set; }
        public DbSet<InventoryLog> InventoryLogs { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Category entity configuration (Self-referencing)
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(c => c.ParentCategory)
                    .WithMany(c => c.SubCategories)
                    .HasForeignKey(c => c.ParentCategoryID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Products)
                    .WithOne(p => p.Category)
                    .HasForeignKey(p => p.CategoryID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Product entity configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price)
                    .HasPrecision(18, 2);
            });

            // Cart entity configuration
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasOne(c => c.User)
                    .WithMany(u => u.Carts)
                    .HasForeignKey(c => c.UserID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CartItem entity configuration
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasOne(ci => ci.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(ci => ci.CartID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ci => ci.Product)
                    .WithMany(p => p.CartItems)
                    .HasForeignKey(ci => ci.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Order entity configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasOne(o => o.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.UserID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(o => o.SubTotal).HasPrecision(18, 2);
                entity.Property(o => o.DiscountAll).HasPrecision(18, 2);
                entity.Property(o => o.TaxAmount).HasPrecision(18, 2);
                entity.Property(o => o.ShippingFee).HasPrecision(18, 2);
                entity.Property(o => o.GrandTotal).HasPrecision(18, 2);
            });

            // OrderDetail entity configuration
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasOne(od => od.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(od => od.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(od => od.Product)
                    .WithMany(p => p.OrderDetails)
                    .HasForeignKey(od => od.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(od => od.UnitPrice).HasPrecision(18, 2);
                entity.Property(od => od.DiscountByItem).HasPrecision(18, 2);
                entity.Property(od => od.LineTotal).HasPrecision(18, 2);
            });

            // Payment entity configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(p => p.Order)
                    .WithMany(o => o.Payments)
                    .HasForeignKey(p => p.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(p => p.Amount).HasPrecision(18, 2);
            });

            // Feedback entity configuration
            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.HasOne(f => f.User)
                    .WithMany(u => u.Feedbacks)
                    .HasForeignKey(f => f.UserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Product)
                    .WithMany(p => p.Feedbacks)
                    .HasForeignKey(f => f.ProductID)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(f => f.Order)
                    .WithMany()
                    .HasForeignKey(f => f.OrderID)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Coupon entity configuration
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.Property(c => c.DiscountValue).HasPrecision(18, 2);
                entity.Property(c => c.MinOrderAmount).HasPrecision(18, 2);
                entity.Property(c => c.MaxDiscount).HasPrecision(18, 2);
                entity.HasIndex(c => c.CouponCode).IsUnique();
            });

            // OrderCoupon entity configuration
            modelBuilder.Entity<OrderCoupon>(entity =>
            {
                entity.HasOne(oc => oc.Order)
                    .WithMany(o => o.OrderCoupons)
                    .HasForeignKey(oc => oc.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(oc => oc.Coupon)
                    .WithMany(c => c.OrderCoupons)
                    .HasForeignKey(oc => oc.CouponID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(oc => oc.DiscountApplied).HasPrecision(18, 2);
            });

            // Shipping entity configuration
            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(s => s.Order)
                    .WithOne(o => o.Shipping)
                    .HasForeignKey<Shipping>(s => s.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Return entity configuration
            modelBuilder.Entity<Return>(entity =>
            {
                entity.HasOne(r => r.Order)
                    .WithMany(o => o.Returns)
                    .HasForeignKey(r => r.OrderID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.User)
                    .WithMany()
                    .HasForeignKey(r => r.UserID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // InventoryLog entity configuration
            modelBuilder.Entity<InventoryLog>(entity =>
            {
                entity.HasOne(il => il.Product)
                    .WithMany(p => p.InventoryLogs)
                    .HasForeignKey(il => il.ProductID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(il => il.Modifier)
                    .WithMany()
                    .HasForeignKey(il => il.UpdatedBy)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Wishlist entity configuration
            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(w => w.User)
                    .WithMany(u => u.Wishlists)
                    .HasForeignKey(w => w.UserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(w => w.Product)
                    .WithMany(p => p.Wishlists)
                    .HasForeignKey(w => w.ProductID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(w => new { w.UserID, w.ProductID }).IsUnique();
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)

        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((BaseEntity)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added)
                {
                    ((BaseEntity)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((BaseEntity)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added)
                {
                    ((BaseEntity)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }
    }
}

