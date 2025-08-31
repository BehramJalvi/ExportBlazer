using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ExportBlazer.Data.Models;
using System.Reflection;

namespace ExportBlazer.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet Properties for all entities
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<RawMaterial> RawMaterials { get; set; }
        public DbSet<ProductRawMaterial> ProductRawMaterials { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoicePayment> InvoicePayments { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<ShippingMethod> ShippingMethods { get; set; }
        public DbSet<Document> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Customer Configuration
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CompanyName);
                entity.HasIndex(e => e.TaxNumber).IsUnique().HasFilter("[TaxNumber] IS NOT NULL");
                
                entity.HasMany(c => c.Orders)
                    .WithOne(o => o.Customer)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Invoices)
                    .WithOne(i => i.Customer)
                    .HasForeignKey(i => i.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Supplier Configuration
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.CompanyName);
                entity.HasIndex(e => e.TaxNumber).IsUnique().HasFilter("[TaxNumber] IS NOT NULL");
                
                entity.HasMany(s => s.PurchaseOrders)
                    .WithOne(po => po.Supplier)
                    .HasForeignKey(po => po.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(s => s.RawMaterials)
                    .WithOne(rm => rm.PreferredSupplier)
                    .HasForeignKey(rm => rm.PreferredSupplierId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Product Configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.SKU).IsUnique().HasFilter("[SKU] IS NOT NULL");
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.HSCode);
                
                entity.HasMany(p => p.OrderItems)
                    .WithOne(oi => oi.Product)
                    .HasForeignKey(oi => oi.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.ProductRawMaterials)
                    .WithOne(prm => prm.Product)
                    .HasForeignKey(prm => prm.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // RawMaterial Configuration
            modelBuilder.Entity<RawMaterial>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.MaterialCode).IsUnique().HasFilter("[MaterialCode] IS NOT NULL");
                entity.HasIndex(e => e.Name);
                
                entity.HasMany(rm => rm.ProductRawMaterials)
                    .WithOne(prm => prm.RawMaterial)
                    .HasForeignKey(prm => prm.RawMaterialId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(rm => rm.PurchaseOrderItems)
                    .WithOne(poi => poi.RawMaterial)
                    .HasForeignKey(poi => poi.RawMaterialId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ProductRawMaterial Configuration (Many-to-Many)
            modelBuilder.Entity<ProductRawMaterial>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.ProductId, e.RawMaterialId }).IsUnique();
                
                entity.HasOne(prm => prm.Product)
                    .WithMany(p => p.ProductRawMaterials)
                    .HasForeignKey(prm => prm.ProductId);

                entity.HasOne(prm => prm.RawMaterial)
                    .WithMany(rm => rm.ProductRawMaterials)
                    .HasForeignKey(prm => prm.RawMaterialId);
            });

            // Order Configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Reference).IsUnique();
                entity.HasIndex(e => e.OrderDate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.CustomerId);
                
                entity.HasOne(o => o.Customer)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(o => o.Items)
                    .WithOne(oi => oi.Order)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(o => o.Invoice)
                    .WithOne(i => i.Order)
                    .HasForeignKey<Invoice>(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // OrderItem Configuration
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.OrderId, e.ProductId });
                
                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.Items)
                    .HasForeignKey(oi => oi.OrderId);

                entity.HasOne(oi => oi.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId);
            });

            // Invoice Configuration
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.InvoiceNumber).IsUnique();
                entity.HasIndex(e => e.InvoiceDate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.OrderId).IsUnique();
                
                entity.HasOne(i => i.Order)
                    .WithOne(o => o.Invoice)
                    .HasForeignKey<Invoice>(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Customer)
                    .WithMany(c => c.Invoices)
                    .HasForeignKey(i => i.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(i => i.Payments)
                    .WithOne(p => p.Invoice)
                    .HasForeignKey(p => p.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // InvoicePayment Configuration
            modelBuilder.Entity<InvoicePayment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.InvoiceId);
                entity.HasIndex(e => e.PaymentDate);
                
                entity.HasOne(ip => ip.Invoice)
                    .WithMany(i => i.Payments)
                    .HasForeignKey(ip => ip.InvoiceId);
            });

            // PurchaseOrder Configuration
            modelBuilder.Entity<PurchaseOrder>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.PONumber).IsUnique();
                entity.HasIndex(e => e.PODate);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.SupplierId);
                
                entity.HasOne(po => po.Supplier)
                    .WithMany(s => s.PurchaseOrders)
                    .HasForeignKey(po => po.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(po => po.Items)
                    .WithOne(poi => poi.PurchaseOrder)
                    .HasForeignKey(poi => poi.PurchaseOrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // PurchaseOrderItem Configuration
            modelBuilder.Entity<PurchaseOrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.PurchaseOrderId, e.RawMaterialId });
                
                entity.HasOne(poi => poi.PurchaseOrder)
                    .WithMany(po => po.Items)
                    .HasForeignKey(poi => poi.PurchaseOrderId);

                entity.HasOne(poi => poi.RawMaterial)
                    .WithMany(rm => rm.PurchaseOrderItems)
                    .HasForeignKey(poi => poi.RawMaterialId);
            });

            // Currency Configuration
            modelBuilder.Entity<Currency>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.LastUpdated).HasDefaultValueSql("GETUTCDATE()");
            });

            // ShippingMethod Configuration
            modelBuilder.Entity<ShippingMethod>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Document Configuration
            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.InvoiceId);
                entity.HasIndex(e => e.PurchaseOrderId);
                entity.HasIndex(e => e.DocumentType);
                
                entity.HasOne(d => d.Order)
                    .WithMany()
                    .HasForeignKey(d => d.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Invoice)
                    .WithMany()
                    .HasForeignKey(d => d.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.PurchaseOrder)
                    .WithMany()
                    .HasForeignKey(d => d.PurchaseOrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Global Query Filters for soft delete
            modelBuilder.Entity<Customer>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<Supplier>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<Product>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<RawMaterial>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<Order>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<Invoice>().HasQueryFilter(e => e.IsActive);
            modelBuilder.Entity<PurchaseOrder>().HasQueryFilter(e => e.IsActive);

            // Seed initial data
            SeedInitialData(modelBuilder);
        }

        private void SeedInitialData(ModelBuilder modelBuilder)
        {
            // Seed Currencies
            modelBuilder.Entity<Currency>().HasData(
                new Currency { Id = 1, Code = "USD", Name = "US Dollar", Symbol = "$", ExchangeRate = 1, LastUpdated = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, IsActive = true },
                new Currency { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", ExchangeRate = 0.92m, LastUpdated = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, IsActive = true },
                new Currency { Id = 3, Code = "GBP", Name = "British Pound", Symbol = "£", ExchangeRate = 0.79m, LastUpdated = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, IsActive = true },
                new Currency { Id = 4, Code = "JPY", Name = "Japanese Yen", Symbol = "¥", ExchangeRate = 149.50m, LastUpdated = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, IsActive = true },
                new Currency { Id = 5, Code = "CNY", Name = "Chinese Yuan", Symbol = "¥", ExchangeRate = 7.24m, LastUpdated = DateTime.UtcNow, CreatedAt = DateTime.UtcNow, IsActive = true }
            );

            // Seed Shipping Methods
            modelBuilder.Entity<ShippingMethod>().HasData(
                new ShippingMethod { Id = 1, Name = "Sea Freight - Standard", Description = "Standard ocean shipping", BaseRate = 500, RatePerKg = 0.50m, EstimatedDays = 30, IsInternational = true, CreatedAt = DateTime.UtcNow, IsActive = true },
                new ShippingMethod { Id = 2, Name = "Air Freight - Express", Description = "Express air shipping", BaseRate = 1500, RatePerKg = 5.00m, EstimatedDays = 5, IsInternational = true, CreatedAt = DateTime.UtcNow, IsActive = true },
                new ShippingMethod { Id = 3, Name = "Air Freight - Standard", Description = "Standard air shipping", BaseRate = 1000, RatePerKg = 3.00m, EstimatedDays = 10, IsInternational = true, CreatedAt = DateTime.UtcNow, IsActive = true },
                new ShippingMethod { Id = 4, Name = "Road Freight", Description = "Ground transportation", BaseRate = 200, RatePerKg = 0.25m, EstimatedDays = 7, IsInternational = false, CreatedAt = DateTime.UtcNow, IsActive = true }
            );
        }

        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateAuditFields()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    entity.CreatedBy = GetCurrentUser();
                }

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = GetCurrentUser();
            }
        }

        private string? GetCurrentUser()
        {
            // This should be implemented to get the current user from HttpContext
            // For now, returning a placeholder
            return "System";
        }
    }
}