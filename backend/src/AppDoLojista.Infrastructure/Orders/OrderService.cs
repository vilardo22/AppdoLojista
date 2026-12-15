using AppDoLojista.Application.Abstractions;
using AppDoLojista.Application.Orders;
using AppDoLojista.Domain.Entities;
using AppDoLojista.Domain.Enums;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Infrastructure.Orders;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _currentTenant;
    private readonly IWhatsAppLinkBuilder _links;

    public OrderService(AppDbContext db, ICurrentTenant currentTenant, IWhatsAppLinkBuilder links)
    {
        _db = db;
        _currentTenant = currentTenant;
        _links = links;
    }

    public async Task<CreateOrderResult> CreateAsync(Guid customerId, CreateOrderRequest request, CancellationToken ct = default)
    {
        if (_currentTenant.TenantId is not { } tenantId)
            throw new OrderException("Loja não resolvida.");

        if (request.Items is null || request.Items.Count == 0)
            throw new OrderException("Carrinho vazio.");

        if (string.IsNullOrWhiteSpace(request.Address))
            throw new OrderException("Endereço de entrega é obrigatório.");

        // Carrega os produtos do carrinho (o filtro de tenant já restringe à loja atual).
        var ids = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _db.Products
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
                throw new OrderException("Quantidade inválida.");
            if (!products.TryGetValue(item.ProductId, out var product))
                throw new OrderException("Produto não encontrado nesta loja.");
            if (!product.IsActive || product.ModerationStatus != ModerationStatus.Approved)
                throw new OrderException($"Produto indisponível: {product.Name}.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        // Decremento ATÔMICO e guardado: só decrementa se houver estoque suficiente.
        foreach (var item in request.Items)
        {
            var affected = await _db.Products
                .Where(p => p.Id == item.ProductId && p.StockQuantity >= item.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity - item.Quantity), ct);

            if (affected != 1)
                throw new OrderException($"Estoque insuficiente para {products[item.ProductId].Name}.");
        }

        var order = new Order
        {
            TenantId = tenantId,
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            Address = request.Address.Trim(),
            Items = request.Items.Select(i => new OrderItem
            {
                TenantId = tenantId,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = products[i.ProductId].Price
            }).ToList()
        };
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        // Monta o link do WhatsApp.
        var tenant = await _db.Tenants.AsNoTracking().FirstAsync(t => t.Id == tenantId, ct);
        var settings = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var number = settings?.WhatsappNumber ?? tenant.WhatsappNumber ?? string.Empty;

        var customer = await _db.Customers.AsNoTracking().FirstAsync(c => c.Id == customerId, ct);
        var data = new WhatsAppOrderData(
            tenant.Name,
            order.Id,
            customer.Name,
            order.Address,
            order.Items.Select(i => new WhatsAppOrderLine(products[i.ProductId].Name, i.Quantity, i.UnitPrice)).ToList(),
            order.Total);

        var url = _links.Build(number, data);
        return new CreateOrderResult(order.Id, order.Total, url);
    }
}
