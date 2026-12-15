using AppDoLojista.Application.Abstractions;
using AppDoLojista.Domain.Entities;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Api.Controllers;

/// <summary>Identificação do cliente comprador (sem senha): CPF/CNPJ + nome + telefone.</summary>
[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICpfCnpjValidator _validator;
    private readonly IJwtTokenService _jwt;

    public CustomersController(AppDbContext db, ICurrentTenant currentTenant, ICpfCnpjValidator validator, IJwtTokenService jwt)
    {
        _db = db;
        _currentTenant = currentTenant;
        _validator = validator;
        _jwt = jwt;
    }

    /// <summary>Identifica (ou cria) o cliente na loja atual e devolve um JWT.</summary>
    [HttpPost("identify")]
    public async Task<IActionResult> Identify(IdentifyRequest req)
    {
        if (_currentTenant.TenantId is not { } tenantId)
            return BadRequest(new { error = "Loja não resolvida pelo subdomínio." });

        if (!_validator.IsValid(req.CpfCnpj))
            return BadRequest(new { error = "CPF/CNPJ inválido." });

        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Phone))
            return BadRequest(new { error = "Nome e telefone são obrigatórios." });

        var cpf = _validator.Normalize(req.CpfCnpj);

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.CpfCnpj == cpf);
        if (customer is null)
        {
            customer = new Customer { TenantId = tenantId, CpfCnpj = cpf, Name = req.Name.Trim(), Phone = req.Phone.Trim() };
            _db.Customers.Add(customer);
        }
        else
        {
            customer.Name = req.Name.Trim();
            customer.Phone = req.Phone.Trim();
        }
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateCustomerToken(tenantId, customer.Id, customer.Name);
        return Ok(new { token, customerId = customer.Id, name = customer.Name });
    }
}

public record IdentifyRequest(string CpfCnpj, string Name, string Phone);
