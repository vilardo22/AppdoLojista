using AppDoLojista.Application.Abstractions;
using AppDoLojista.Domain.Entities;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Api.Controllers.Platform;

/// <summary>
/// Endpoints de plataforma (super-admin) para criar/listar lojas.
/// DEV: ainda sem autenticação — proteger com role platform_admin na Fase 5.
/// </summary>
[ApiController]
[Route("api/platform/tenants")]
public class TenantsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _currentTenant;

    public TenantsController(AppDbContext db, ICurrentTenant currentTenant)
    {
        _db = db;
        _currentTenant = currentTenant;
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        _currentTenant.SetSuperAdmin();
        var tenants = await _db.Tenants
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TenantDto(t.Id, t.Slug, t.Name, t.Status.ToString()))
            .ToListAsync();
        return Ok(tenants);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTenantDto dto)
    {
        _currentTenant.SetSuperAdmin();

        var slug = dto.Slug.Trim().ToLowerInvariant();
        if (await _db.Tenants.AnyAsync(t => t.Slug == slug))
            return Conflict(new { error = "Slug já existe." });

        var tenant = new Tenant
        {
            Slug = slug,
            Name = dto.Name,
            WhatsappNumber = dto.WhatsappNumber
        };
        _db.Tenants.Add(tenant);
        _db.StoreSettings.Add(new StoreSettings { TenantId = tenant.Id, WhatsappNumber = dto.WhatsappNumber });
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(List), new { id = tenant.Id },
            new TenantDto(tenant.Id, tenant.Slug, tenant.Name, tenant.Status.ToString()));
    }
}

public record TenantDto(Guid Id, string Slug, string Name, string Status);
public record CreateTenantDto(string Slug, string Name, string? WhatsappNumber);
