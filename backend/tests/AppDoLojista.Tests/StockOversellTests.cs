using AppDoLojista.Application.Orders;
using AppDoLojista.Domain.Entities;
using AppDoLojista.Infrastructure.Messaging;
using AppDoLojista.Infrastructure.Orders;
using Xunit;

namespace AppDoLojista.Tests;

/// <summary>
/// Garante que o decremento de estoque é guardado contra oversell.
/// (SQLite in-memory, sequencial — teste de concorrência real roda contra Postgres,
/// ver Planner/Fase 6.)
/// </summary>
public class StockOversellTests
{
    [Fact]
    public async Task Second_Order_Fails_When_Stock_Insufficient()
    {
        using var conn = TestDb.OpenSqlite();
        var tenantId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        // Seed (super-admin)
        using (var ctx = TestDb.Sqlite(conn, TestDb.SuperAdmin()))
        {
            ctx.Database.EnsureCreated();
            ctx.Tenants.Add(new Tenant { Id = tenantId, Slug = "loja", Name = "Loja", WhatsappNumber = "5511999999999" });
            ctx.Customers.Add(new Customer { Id = customerId, TenantId = tenantId, CpfCnpj = "11144477735", Name = "Cliente", Phone = "11999" });
            ctx.Products.Add(new Product { Id = productId, TenantId = tenantId, Name = "Produto", Price = 50m, IsActive = true, StockQuantity = 5 });
            ctx.SaveChanges();
        }

        var tenant = TestDb.ForTenant(tenantId);
        using (var ctx = TestDb.Sqlite(conn, tenant))
        {
            var svc = new OrderService(ctx, tenant, new WhatsAppLinkBuilder());

            var r1 = await svc.CreateAsync(customerId, new CreateOrderRequest(
                new[] { new OrderItemRequest(productId, 3) }, "Rua X, 123"));
            Assert.Equal(150m, r1.Total);
            Assert.Contains("wa.me", r1.WhatsAppUrl);

            // Só restam 2 em estoque → pedido de 3 deve falhar.
            await Assert.ThrowsAsync<OrderException>(() =>
                svc.CreateAsync(customerId, new CreateOrderRequest(
                    new[] { new OrderItemRequest(productId, 3) }, "Rua X, 123")));
        }

        using (var ctx = TestDb.Sqlite(conn, TestDb.SuperAdmin()))
        {
            var product = ctx.Products.Single(p => p.Id == productId);
            Assert.Equal(2, product.StockQuantity);          // não ficou negativo
            Assert.Equal(1, ctx.Orders.Count());             // só o 1º pedido foi criado
        }
    }
}
