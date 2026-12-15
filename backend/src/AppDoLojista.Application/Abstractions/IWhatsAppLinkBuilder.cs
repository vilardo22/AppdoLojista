namespace AppDoLojista.Application.Abstractions;

/// <summary>Dados mínimos para montar a mensagem de pedido no WhatsApp.</summary>
public record WhatsAppOrderLine(string ProductName, int Quantity, decimal UnitPrice);

public record WhatsAppOrderData(
    string StoreName,
    Guid OrderId,
    string CustomerName,
    string Address,
    IReadOnlyList<WhatsAppOrderLine> Lines,
    decimal Total);

/// <summary>Monta o deep link https://wa.me/{numero}?text={mensagem} (URL-encoded).</summary>
public interface IWhatsAppLinkBuilder
{
    string Build(string whatsappNumber, WhatsAppOrderData data);
}
