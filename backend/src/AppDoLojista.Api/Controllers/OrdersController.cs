using AppDoLojista.Application.Abstractions;
using AppDoLojista.Application.Orders;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Api.Controllers;

/// <summary>Pedidos do cliente na loja atual. Requer token de cliente.</summary>
[ApiController]
[Route("api/orders")]
[Authorize(Roles = "customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _currentTenant;

    public OrdersController(IOrderService orders, AppDbContext db, ICurrentTenant currentTenant)
    {
        _orders = orders;
        _db = db;
        _currentTenant = currentTenant;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request, CancellationToken ct)
    {
        if (!TryGetCustomer(out var customerId))
            return Unauthorized();

        try
        {
            var result = await _orders.CreateAsync(customerId, request, ct);
            return Ok(result);
        }
        catch (OrderException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        if (!TryGetCustomer(out var customerId))
            return Unauthorized();

        var orders = await _db.Orders
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.Status.ToString(),
                o.Total,
                o.CreatedAt,
                o.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice)).ToList()))
            .ToListAsync(ct);

        return Ok(orders);
    }

    /// <summary>Lê o cliente do token e garante que o token pertence à loja do subdomínio.</summary>
    private bool TryGetCustomer(out Guid customerId)
    {
        customerId = Guid.Empty;
        var sub = User.FindFirst("sub")?.Value;
        var tenantClaim = User.FindFirst("tenant_id")?.Value;

        if (!Guid.TryParse(sub, out customerId)) return false;
        if (!Guid.TryParse(tenantClaim, out var tokenTenant)) return false;

        // O token precisa ser da mesma loja resolvida pelo subdomínio.
        return _currentTenant.TenantId == tokenTenant;
    }
}

public record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);
public record OrderSummaryDto(Guid Id, string Status, decimal Total, DateTime CreatedAt, IReadOnlyList<OrderItemDto> Items);
