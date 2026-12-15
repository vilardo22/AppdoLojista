using AppDoLojista.Application.Abstractions;
using AppDoLojista.Domain.Enums;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AppDoLojista.Infrastructure.BackgroundJobs;

/// <summary>
/// Varre pedidos PENDING vencidos (por loja, conforme OrderExpirationHours),
/// marca como EXPIRED e devolve o estoque reservado. Roda cross-tenant (super-admin).
/// </summary>
public class OrderExpirationService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderExpirationService> _logger;

    public OrderExpirationService(IServiceScopeFactory scopeFactory, ILogger<OrderExpirationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha ao expirar pedidos pendentes.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var currentTenant = scope.ServiceProvider.GetRequiredService<ICurrentTenant>();
        currentTenant.SetSuperAdmin(); // cross-tenant

        var now = DateTime.UtcNow;

        var pending = await db.Orders.Where(o => o.Status == OrderStatus.Pending).ToListAsync(ct);
        if (pending.Count == 0) return;

        var hoursByTenant = await db.StoreSettings.ToDictionaryAsync(s => s.TenantId, s => s.OrderExpirationHours, ct);

        var toExpire = pending.Where(o =>
        {
            var hours = hoursByTenant.TryGetValue(o.TenantId, out var h) ? h : 24;
            return now - o.CreatedAt > TimeSpan.FromHours(hours);
        }).ToList();

        if (toExpire.Count == 0) return;

        var orderIds = toExpire.Select(o => o.Id).ToList();
        var items = await db.OrderItems.Where(i => orderIds.Contains(i.OrderId)).ToListAsync(ct);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        foreach (var group in items.GroupBy(i => i.ProductId))
        {
            var qty = group.Sum(i => i.Quantity);
            await db.Products
                .Where(p => p.Id == group.Key)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQuantity, p => p.StockQuantity + qty), ct);
        }

        foreach (var order in toExpire)
            order.Status = OrderStatus.Expired;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        _logger.LogInformation("Pedidos expirados: {Count}", toExpire.Count);
    }
}
