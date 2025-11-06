using Microsoft.EntityFrameworkCore;
using RiceStoreManagement.API.Models;
using System.Linq.Expressions;
using System.Reflection;

namespace RiceStoreManagement.API.Data
{
    /// <summary>
    /// Central EF Core DbContext for the RiceStoreManagement domain.
    /// Manages database connections, entity configuration, and lifecycle auditing.
    /// </summary>
    public sealed class ApplicationDbContext : DbContext
    {
        // ==============================================================
        // 🔹 DbSets — Domain Aggregates
        // ==============================================================
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
      //  public DbSet<Customer> Customers => Set<Customer>();

        // ==============================================================
        // 🔹 Constructors
        // ==============================================================
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ==============================================================
        // 🔹 Model Configuration
        // ==============================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply configurations automatically from Assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Add global filters, indexes, and relationships
            ConfigureGlobalFilters(modelBuilder);
            ConfigureRelationships(modelBuilder);
        }

        // ==============================================================
        // 🔹 Global Filters (Soft Deletes)
        // ==============================================================
        private static void ConfigureGlobalFilters(ModelBuilder modelBuilder)
        {
            // Automatically exclude soft-deleted entities
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var prop = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                    var compare = Expression.Equal(prop, Expression.Constant(false));
                    var lambda = Expression.Lambda(compare, parameter);
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }

        // ==============================================================
        // 🔹 Relationship Configuration
        // ==============================================================
        private static void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category!)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Example: Customer future orders or invoices
            // modelBuilder.Entity<Customer>()
            //     .HasMany(c => c.Orders)
            //     .WithOne(o => o.Customer)
            //     .HasForeignKey(o => o.CustomerId)
            //     .OnDelete(DeleteBehavior.Restrict);
        }

        // ==============================================================
        // 🔹 SaveChanges Override — Auto Audit Tracking
        // ==============================================================
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            ApplyAuditInformation();
            return base.SaveChanges();
        }

        // ==============================================================
        // 🔹 Audit Handler
        // ==============================================================
        private void ApplyAuditInformation()
        {
            var entries = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified);

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.SetCreated("system");
                        break;

                    case EntityState.Modified:
                        entry.Entity.SetUpdated("system");
                        break;
                }
            }
        }
    }
}
