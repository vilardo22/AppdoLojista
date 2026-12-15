using AppDoLojista.Application.Abstractions;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Api.Middleware;

/// <summary>
/// Resolve a loja (tenant) a partir do subdomínio do Host e preenche ICurrentTenant.
/// Ex.: "minhaloja.appdolojista.com.br" -> slug "minhaloja".
/// Subdomínios reservados (api, www, admin, app) são ignorados — nesses casos
/// o tenant deve vir do claim do JWT (hook a implementar na autenticação).
/// </summary>
public class TenantResolutionMiddleware
{
    private static readonly HashSet<string> Reserved =
        new(StringComparer.OrdinalIgnoreCase) { "www", "api", "admin", "app" };

    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, AppDbContext db, ICurrentTenant currentTenant)
    {
        var slug = ExtractSlug(context.Request.Host.Host);

        if (!string.IsNullOrEmpty(slug) && !Reserved.Contains(slug))
        {
            var tenant = await db.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Slug == slug);

            if (tenant is not null)
            {
                context.Items["TenantId"] = tenant.Id;
                context.Items["TenantStatus"] = tenant.Status;
                currentTenant.SetTenant(tenant.Id);
            }
        }

        await _next(context);
    }

    /// <summary>Extrai o 1º rótulo como slug: sub.localhost (dev) ou sub.dominio.tld (prod).</summary>
    private static string? ExtractSlug(string host)
    {
        var labels = host.Split('.');
        if (labels.Length >= 2 && labels[^1].Equals("localhost", StringComparison.OrdinalIgnoreCase))
            return labels[0];
        if (labels.Length >= 3)
            return labels[0];
        return null;
    }
}
