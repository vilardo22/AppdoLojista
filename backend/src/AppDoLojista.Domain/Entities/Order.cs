using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>Pedido. Criado como Pending no checkout; status manual/expiração. Tenant-scoped.</summary>
public class Order : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Total { get; set; }
    /// <summary>Endereço de entrega (texto livre, informado no checkout).</summary>
    public string Address { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
