using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>Banner do carrossel da home da loja. Tenant-scoped.</summary>
public class Banner : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    /// <summary>Usado como texto alternativo da imagem.</summary>
    public string Title { get; set; } = null!;
    public string ImagePath { get; set; } = null!;
    public string? LinkUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
