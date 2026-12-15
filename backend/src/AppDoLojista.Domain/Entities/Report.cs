using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// Denúncia de loja/produto/avaliação. Lida pelo super-admin (cross-tenant),
/// por isso NÃO é tenant-scoped (não recebe o global query filter).
/// Denúncia é pública: reporter pode ser anônimo.
/// </summary>
public class Report : BaseEntity
{
    public ReportTargetType TargetType { get; set; }
    public Guid TargetId { get; set; }
    /// <summary>Loja alvo (para agrupar/priorizar).</summary>
    public Guid TenantId { get; set; }

    public Guid? ReporterCustomerId { get; set; }
    public string? ReporterContact { get; set; }
    public string? ReporterIp { get; set; }

    public ReportReason ReasonCategory { get; set; }
    public string? Description { get; set; }

    public ReportStatus Status { get; set; } = ReportStatus.Open;
    public Guid? ResolvedBy { get; set; }
    public string? Resolution { get; set; }
}
