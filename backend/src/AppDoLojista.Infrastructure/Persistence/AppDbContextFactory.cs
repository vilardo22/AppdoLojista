using AppDoLojista.Infrastructure.Multitenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AppDoLojista.Infrastructure.Persistence;

/// <summary>
/// Fábrica usada apenas em design-time (ex.: `dotnet ef migrations add`),
/// já que o AppDbContext exige ICurrentTenant no construtor.
/// A connection string aqui só precisa ser válida para gerar migrations.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("APPDOLOJISTA_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=appdolojista;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContext(options, new CurrentTenant());
    }
}
