using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// Avaliação da loja por compra verificada. Uma por pedido (índice único em OrderId).
/// Tenant-scoped.
/// </summary>
public class StoreReview : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    /// <summary>Pedido que ancora a avaliação (compra verificada).</summary>
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int Rating { get; set; }
    public string? Comment { get; set; }
    /// <summary>Resposta pública do lojista.</summary>
    public string? StoreReply { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Visible;
}
