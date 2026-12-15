namespace AppDoLojista.Application.Abstractions;

/// <summary>
/// Representa o tenant (loja) da requisição atual. Preenchido pelo middleware
/// (via subdomínio) ou pela autenticação (claim do JWT). Lido pelo DbContext
/// para aplicar o global query filter.
/// </summary>
public interface ICurrentTenant
{
    /// <summary>Loja da requisição. Null quando não resolvida.</summary>
    Guid? TenantId { get; }

    /// <summary>Contexto de super-admin: ignora o filtro de tenant (acesso cross-tenant).</summary>
    bool IsSuperAdmin { get; }

    void SetTenant(Guid tenantId);
    void SetSuperAdmin();
}
