using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>Produto do catálogo da loja. Tenant-scoped.</summary>
public class Product : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Estoque numérico. Decrementado na criação do pedido; restaurado em cancelamento/expiração.</summary>
    public int StockQuantity { get; set; }
    public int? LowStockThreshold { get; set; }

    /// <summary>Revisão automática quando casa com a denylist de palavras-chave.</summary>
    public ModerationStatus ModerationStatus { get; set; } = ModerationStatus.Approved;

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }
}
