using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// A loja (tenant). NÃO implementa ITenantEntity: ela É o tenant,
/// então não é filtrada pelo global query filter — é resolvida pelo subdomínio (Slug).
/// </summary>
public class Tenant : BaseEntity
{
    /// <summary>Subdomínio único da loja (ex.: "minhaloja").</summary>
    public string Slug { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? LogoPath { get; set; }
    public string PrimaryColor { get; set; } = "#FF7622";
    public string? WhatsappNumber { get; set; }
    public TenantStatus Status { get; set; } = TenantStatus.Trial;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Unverified;

    public Guid? PlanId { get; set; }
    public Plan? Plan { get; set; }

    /// <summary>Agregados denormalizados de avaliação (recalculados a cada review).</summary>
    public double AvgRating { get; set; }
    public int RatingCount { get; set; }

    public Subscription? Subscription { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Banner> Banners { get; set; } = new List<Banner>();
}
