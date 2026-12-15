namespace AppDoLojista.Application.Orders;

public record OrderItemRequest(Guid ProductId, int Quantity);

public record CreateOrderRequest(IReadOnlyList<OrderItemRequest> Items, string Address);

public record CreateOrderResult(Guid OrderId, decimal Total, string WhatsAppUrl);

/// <summary>Erros de negócio na criação de pedido (mapeados para 4xx na API).</summary>
public class OrderException : Exception
{
    public OrderException(string message) : base(message) { }
}
