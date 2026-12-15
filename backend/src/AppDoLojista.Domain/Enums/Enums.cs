namespace AppDoLojista.Domain.Enums;

/// <summary>Ciclo de vida da loja (dirigido pela assinatura).</summary>
public enum TenantStatus { Trial, Active, PastDue, Suspended, Cancelled }

/// <summary>Verificação do lojista no cadastro (anti-abuso/rastreabilidade).</summary>
public enum VerificationStatus { Unverified, Pending, Verified, Rejected }

/// <summary>Ciclo de vida do pedido.</summary>
public enum OrderStatus { Pending, Completed, Cancelled, Expired }

/// <summary>Estado da assinatura (espelha o Asaas).</summary>
public enum SubscriptionStatus { Trialing, Active, PastDue, Suspended, Cancelled }

/// <summary>Estado de uma cobrança (espelha o Asaas).</summary>
public enum PaymentStatus { Pending, Confirmed, Failed, Refunded }

/// <summary>Moderação de produto (denylist de palavras-chave → Pending).</summary>
public enum ModerationStatus { Approved, Pending, Blocked }

/// <summary>Visibilidade de uma avaliação.</summary>
public enum ReviewStatus { Visible, Hidden, Pending }

/// <summary>Alvo de uma denúncia.</summary>
public enum ReportTargetType { Store, Product, Review }

/// <summary>Motivo de uma denúncia.</summary>
public enum ReportReason { Illicit, Counterfeit, Scam, Inappropriate, Other }

/// <summary>Estado de uma denúncia na fila de moderação.</summary>
public enum ReportStatus { Open, Reviewing, Actioned, Dismissed }

/// <summary>Severidade de um termo proibido.</summary>
public enum KeywordSeverity { Low, Medium, High }
