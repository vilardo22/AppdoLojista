using AppDoLojista.Application.Abstractions;
using AppDoLojista.Domain.Entities;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Api.Controllers;

/// <summary>
/// Catálogo da loja atual. Demonstra o isolamento: nenhuma query passa TenantId
/// explicitamente — o global query filter do AppDbContext já restringe ao tenant
/// resolvido pelo subdomínio.
/// </summary>
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentTenant _currentTenant;

    public ProductsController(AppDbContext db, ICurrentTenant currentTenant)
    {
        _db = db;
        _currentTenant = currentTenant;
    }

    /// <summary>Lista produtos ativos da loja do subdomínio (vitrine).</summary>
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var products = await _db.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.ImagePath, p.StockQuantity))
            .ToListAsync();

        return Ok(products);
    }

    /// <summary>Cria um produto na loja atual (TenantId carimbado automaticamente).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        if (_currentTenant.TenantId is null)
            return BadRequest(new { error = "Loja não resolvida pelo subdomínio." });

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(List), new { id = product.Id },
            new ProductDto(product.Id, product.Name, product.Description, product.Price, product.ImagePath, product.StockQuantity));
    }
}

public record ProductDto(Guid Id, string Name, string? Description, decimal Price, string? ImagePath, int StockQuantity);
public record CreateProductDto(string Name, string? Description, decimal Price, int StockQuantity);
