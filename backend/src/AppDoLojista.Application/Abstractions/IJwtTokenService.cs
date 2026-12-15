namespace AppDoLojista.Application.Abstractions;

/// <summary>Emissão de tokens JWT.</summary>
public interface IJwtTokenService
{
    /// <summary>Token do cliente comprador (claims: sub, tenant_id, name, role=customer).</summary>
    string GenerateCustomerToken(Guid tenantId, Guid customerId, string name);
}
