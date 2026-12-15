using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>Lojista (admin da própria loja). E-mail + senha (BCrypt). Tenant-scoped.</summary>
public class StoreAdmin : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
}
