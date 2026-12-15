using AppDoLojista.Domain.Entities;
using Xunit;

namespace AppDoLojista.Tests;

public class MultiTenantIsolationTests
{
    [Fact]
    public void Store_Only_Sees_Its_Own_Products()
    {
        var db = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        using (var seed = TestDb.InMemory(TestDb.SuperAdmin(), db))
        {
            seed.Products.Add(new Product { TenantId = tenantA, Name = "A1", Price = 10, IsActive = true, StockQuantity = 1 });
            seed.Products.Add(new Product { TenantId = tenantB, Name = "B1", Price = 10, IsActive = true, StockQuantity = 1 });
            seed.SaveChanges();
        }

        using (var ctx = TestDb.InMemory(TestDb.ForTenant(tenantA), db))
        {
            var products = ctx.Products.ToList();
            Assert.Single(products);
            Assert.Equal("A1", products[0].Name);
        }

        using (var ctx = TestDb.InMemory(TestDb.ForTenant(tenantB), db))
        {
            var products = ctx.Products.ToList();
            Assert.Single(products);
            Assert.Equal("B1", products[0].Name);
        }
    }

    [Fact]
    public void SuperAdmin_Sees_All_Tenants()
    {
        var db = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        using (var seed = TestDb.InMemory(TestDb.SuperAdmin(), db))
        {
            seed.Products.Add(new Product { TenantId = tenantA, Name = "A1", Price = 10, StockQuantity = 1 });
            seed.Products.Add(new Product { TenantId = tenantB, Name = "B1", Price = 10, StockQuantity = 1 });
            seed.SaveChanges();
        }

        using (var ctx = TestDb.InMemory(TestDb.SuperAdmin(), db))
        {
            Assert.Equal(2, ctx.Products.Count());
        }
    }

    [Fact]
    public void Unresolved_Tenant_Sees_Nothing()
    {
        var db = Guid.NewGuid().ToString();
        var tenantA = Guid.NewGuid();

        using (var seed = TestDb.InMemory(TestDb.SuperAdmin(), db))
        {
            seed.Products.Add(new Product { TenantId = tenantA, Name = "A1", Price = 10, StockQuantity = 1 });
            seed.SaveChanges();
        }

        // CurrentTenant sem tenant e sem super-admin => default seguro: nada.
        using (var ctx = TestDb.InMemory(new AppDoLojista.Infrastructure.Multitenancy.CurrentTenant(), db))
        {
            Assert.Empty(ctx.Products.ToList());
        }
    }
}
