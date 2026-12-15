using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>Configurações por loja. PK = TenantId (1:1 com a loja). Tenant-scoped.</summary>
public class StoreSettings : ITenantEntity
{
    public Guid TenantId { get; set; }
    public string? WhatsappNumber { get; set; }
    public int OrderExpirationHours { get; set; } = 24;
    public int LowStockThresholdDefault { get; set; } = 5;
    /// <summary>Dias para liberar avaliação de pedido ainda Pending (regra 20).</summary>
    public int ReviewUnlockDays { get; set; } = 7;
}
