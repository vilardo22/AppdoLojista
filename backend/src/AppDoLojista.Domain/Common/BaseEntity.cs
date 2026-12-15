namespace AppDoLojista.Domain.Common;

/// <summary>Base para todas as entidades. Id e data de criação.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
