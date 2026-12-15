using AppDoLojista.Application.Abstractions;
using AppDoLojista.Application.Orders;
using AppDoLojista.Infrastructure.BackgroundJobs;
using AppDoLojista.Infrastructure.Messaging;
using AppDoLojista.Infrastructure.Multitenancy;
using AppDoLojista.Infrastructure.Orders;
using AppDoLojista.Infrastructure.Persistence;
using AppDoLojista.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AppDoLojista.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Scoped: um tenant resolvido por requisição.
        services.AddScoped<ICurrentTenant, CurrentTenant>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Serviços de domínio/aplicação
        services.AddSingleton<ICpfCnpjValidator, CpfCnpjValidator>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IWhatsAppLinkBuilder, WhatsAppLinkBuilder>();
        services.AddScoped<IOrderService, OrderService>();

        // Job de expiração de pedidos pendentes
        services.AddHostedService<OrderExpirationService>();

        return services;
    }
}
