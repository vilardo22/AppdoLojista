using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>Super-admin da plataforma. Acesso cross-tenant (sempre auditado). 2FA recomendado.</summary>
public class PlatformAdmin : BaseEntity
{
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool IsTwoFactorEnabled { get; set; }
}
