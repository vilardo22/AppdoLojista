using System.Linq.Expressions;
using AppDoLojista.Application.Abstractions;
using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core. O coração do isolamento multi-tenant está aqui:
/// toda entidade que implementa ITenantEntity recebe um GLOBAL QUERY FILTER
/// por TenantId, resolvido a partir de ICurrentTenant a cada consulta.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly ICurrentTenant _currentTenant;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    // Plataforma / billing (não tenant-scoped)
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PlatformAdmin> PlatformAdmins => Set<PlatformAdmin>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ProhibitedKeyword> ProhibitedKeywords => Set<ProhibitedKeyword>();

    // Dados da loja (tenant-scoped)
    public DbSet<StoreAdmin> StoreAdmins => Set<StoreAdmin>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<StoreSettings> StoreSettings => Set<StoreSettings>();
    public DbSet<StoreReview> StoreReviews => Set<StoreReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Índices e relacionamentos ----
        modelBuilder.Entity<Tenant>().HasIndex(t => t.Slug).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(c => new { c.TenantId, c.CpfCnpj }).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => new { c.TenantId, c.Name }).IsUnique();
        modelBuilder.Entity<StoreReview>().HasIndex(r => r.OrderId).IsUnique();
        modelBuilder.Entity<ProhibitedKeyword>().HasIndex(k => k.Term).IsUnique();
        modelBuilder.Entity<StoreSettings>().HasKey(s => s.TenantId);

        // Categoria em uso não pode ser excluída (soft delete via IsActive).
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tenant>()
            .HasOne(t => t.Subscription)
            .WithOne(s => s.Tenant)
            .HasForeignKey<Subscription>(s => s.TenantId);

        // Precisão monetária
        foreach (var p in new[]
        {
            modelBuilder.Entity<Product>().Property(x => x.Price),
            modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice),
            modelBuilder.Entity<Order>().Property(x => x.Total),
            modelBuilder.Entity<Plan>().Property(x => x.MonthlyPrice),
            modelBuilder.Entity<Payment>().Property(x => x.Amount),
        })
        {
            p.HasPrecision(12, 2);
        }

        // ---- GLOBAL QUERY FILTER por tenant (defesa primária de isolamento) ----
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(nameof(BuildTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);
                var filter = (LambdaExpression)method.Invoke(this, null)!;
                entityType.SetQueryFilter(filter);
            }
        }
    }

    /// <summary>
    /// Filtro: super-admin vê tudo; caso contrário, só linhas do tenant atual.
    /// Com TenantId nulo e sem super-admin, não retorna nada (default seguro).
    /// </summary>
    private LambdaExpression BuildTenantFilter<TEntity>() where TEntity : class, ITenantEntity
    {
        Expression<Func<TEntity, bool>> filter =
            e => _currentTenant.IsSuperAdmin || e.TenantId == _currentTenant.TenantId;
        return filter;
    }

    /// <summary>
    /// Carimba automaticamente o TenantId em inserts de entidades tenant-scoped,
    /// evitando esquecer de setar na camada de serviço.
    /// </summary>
    public override int SaveChanges()
    {
        StampTenant();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenant();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampTenant()
    {
        if (_currentTenant.TenantId is not { } tenantId) return;

        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            if (entry.State == EntityState.Added && entry.Entity.TenantId == Guid.Empty)
            {
                entry.Entity.TenantId = tenantId;
            }
        }
    }
}
