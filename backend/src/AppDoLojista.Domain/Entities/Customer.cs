using AppDoLojista.Domain.Common;

namespace AppDoLojista.Domain.Entities;

/// <summary>
/// Cliente comprador. Identifica-se sem senha (CPF/CNPJ + telefone).
/// Identificador único POR LOJA: índice único (TenantId, CpfCnpj).
/// </summary>
public class Customer : BaseEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    /// <summary>Somente dígitos; validado pelos dígitos verificadores.</summary>
    public string CpfCnpj { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
