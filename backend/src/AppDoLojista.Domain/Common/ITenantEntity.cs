namespace AppDoLojista.Domain.Common;

/// <summary>
/// Marca uma entidade como pertencente a uma loja (tenant).
/// Toda entidade que implementa isto recebe o global query filter por TenantId
/// no AppDbContext — é a defesa primária de isolamento entre lojas.
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; set; }
}
