using AppDoLojista.Domain.Common;
using AppDoLojista.Domain.Enums;

namespace AppDoLojista.Domain.Entities;

/// <summary>Termo proibido (global). Produto que casa entra em revisão (ModerationStatus.Pending).</summary>
public class ProhibitedKeyword : BaseEntity
{
    public string Term { get; set; } = null!;
    public KeywordSeverity Severity { get; set; } = KeywordSeverity.Medium;
    public bool IsActive { get; set; } = true;
}
