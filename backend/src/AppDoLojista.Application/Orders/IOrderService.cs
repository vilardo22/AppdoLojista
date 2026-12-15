namespace AppDoLojista.Application.Orders;

public interface IOrderService
{
    /// <summary>
    /// Cria um pedido PENDING para o cliente na loja atual, decrementando o estoque
    /// de forma atômica (transação + decremento guardado contra oversell), e retorna
    /// o link do WhatsApp para o checkout.
    /// </summary>
    Task<CreateOrderResult> CreateAsync(Guid customerId, CreateOrderRequest request, CancellationToken ct = default);
}
