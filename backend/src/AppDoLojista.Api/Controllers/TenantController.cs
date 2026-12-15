using AppDoLojista.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AppDoLojista.Api.Controllers;

/// <summary>Diagnóstico: mostra qual loja foi resolvida pelo subdomínio na requisição atual.</summary>
[ApiController]
[Route("api/tenant")]
public class TenantController : ControllerBase
{
    private readonly ICurrentTenant _currentTenant;

    public TenantController(ICurrentTenant currentTenant) => _currentTenant = currentTenant;

    [HttpGet("current")]
    public IActionResult Current() => Ok(new
    {
        tenantId = _currentTenant.TenantId,
        isSuperAdmin = _currentTenant.IsSuperAdmin,
        resolved = _currentTenant.TenantId is not null
    });
}
