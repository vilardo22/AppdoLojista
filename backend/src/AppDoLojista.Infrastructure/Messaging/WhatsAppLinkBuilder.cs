using System.Linq;
using System.Text;
using AppDoLojista.Application.Abstractions;

namespace AppDoLojista.Infrastructure.Messaging;

public class WhatsAppLinkBuilder : IWhatsAppLinkBuilder
{
    public string Build(string whatsappNumber, WhatsAppOrderData data)
    {
        var number = new string((whatsappNumber ?? string.Empty).Where(char.IsDigit).ToArray());

        var sb = new StringBuilder();
        sb.AppendLine($"*{data.StoreName}* — Novo pedido");
        sb.AppendLine($"Pedido: {data.OrderId}");
        sb.AppendLine($"Cliente: {data.CustomerName}");
        sb.AppendLine();
        foreach (var line in data.Lines)
            sb.AppendLine($"{line.Quantity}x {line.ProductName} — {Money(line.UnitPrice * line.Quantity)}");
        sb.AppendLine();
        sb.AppendLine($"Total: {Money(data.Total)}");
        sb.AppendLine($"Entrega: {data.Address}");

        var text = Uri.EscapeDataString(sb.ToString());
        return $"https://wa.me/{number}?text={text}";
    }

    private static string Money(decimal value) => value.ToString("C", new System.Globalization.CultureInfo("pt-BR"));
}
