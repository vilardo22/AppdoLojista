using AppDoLojista.Application.Abstractions;

namespace AppDoLojista.Infrastructure.Multitenancy;

/// <summary>Implementação scoped de ICurrentTenant (um por requisição).</summary>
public sealed class CurrentTenant : ICurrentTenant
{
    public Guid? TenantId { get; private set; }
    public bool IsSuperAdmin { get; private set; }

    public void SetTenant(Guid tenantId)
    {
        TenantId = tenantId;
        IsSuperAdmin = false;
    }

    public void SetSuperAdmin() => IsSuperAdmin = true;
}
