using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// Categoria de produto. Uma por produto (opcional).
/// Índice único (TenantId, Name). Exclusão em uso bloqueada (Restrict); soft delete via IsActive.
/// </summary>
public class Category : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
