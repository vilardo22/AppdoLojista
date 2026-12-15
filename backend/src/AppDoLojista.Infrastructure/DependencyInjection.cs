using AppDoLojista.Application.Abstractions;
using AppDoLojista.Infrastructure.Multitenancy;
using AppDoLojista.Infrastructure.Persistence;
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

        return services;
    }
}
