using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// Assinatura da loja (1:1 com Tenant). Entidade de plataforma/billing:
/// NÃO é tenant-scoped (gerida pelo super-admin / webhook do Asaas).
/// </summary>
public class Subscription : BaseEntity
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    public Guid PlanId { get; set; }
    public Plan Plan { get; set; } = null!;

    /// <summary>Id da assinatura no Asaas.</summary>
    public string? AsaasSubscriptionId { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Trialing;
    public DateTime? TrialEndsAt { get; set; }
    public DateTime? CurrentPeriodEnd { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
