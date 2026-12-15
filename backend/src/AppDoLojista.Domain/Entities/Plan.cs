using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>Plano de assinatura. Define limites/recursos (gating por plano).</summary>
public class Plan : BaseEntity
{
    public string Name { get; set; } = null!;
    public decimal MonthlyPrice { get; set; }
    public int MaxProducts { get; set; }
    public int MaxBanners { get; set; }
    public bool CrmEnabled { get; set; }
    public bool CategoriesEnabled { get; set; }
    public bool CustomDomainEnabled { get; set; }
    public int MaxAgents { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
