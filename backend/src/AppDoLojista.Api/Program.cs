using System.Text;
using AppDoLojista.Api.Middleware;
using AppDoLojista.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ---- Serviços ----
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Host=localhost;Port=5432;Database=appdolojista;Username=postgres;Password=postgres";
builder.Services.AddInfrastructure(connectionString);

// JWT (esqueleto — emissão de token entra com os endpoints de auth).
var jwtKey = builder.Configuration["Jwt:Key"] ?? "troque-esta-chave-de-desenvolvimento-com-ao-menos-32-bytes";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "appdolojista",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "appdolojista",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// CORS para o frontend (storefront em subdomínios *.localhost no dev).
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy => policy
        .SetIsOriginAllowed(_ => true) // DEV: refinar para domínios da plataforma em produção
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var app = builder.Build();

// ---- Pipeline ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

// Resolve o tenant pelo subdomínio ANTES dos controllers, para o global query filter valer.
app.UseMiddleware<TenantResolutionMiddleware>();

app.MapControllers();

app.Run();
