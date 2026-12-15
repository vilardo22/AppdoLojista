using AppDoLojista.Infrastructure.Multitenancy;
using AppDoLojista.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AppDoLojista.Tests;

internal static class TestDb
{
    public static CurrentTenant SuperAdmin()
    {
        var t = new CurrentTenant();
        t.SetSuperAdmin();
        return t;
    }

    public static CurrentTenant ForTenant(Guid id)
    {
        var t = new CurrentTenant();
        t.SetTenant(id);
        return t;
    }

    public static AppDbContext InMemory(CurrentTenant tenant, string dbName) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(dbName).Options, tenant);

    /// <summary>Conexão SQLite in-memory aberta (precisa ficar viva enquanto o teste roda).</summary>
    public static SqliteConnection OpenSqlite()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        return conn;
    }

    public static AppDbContext Sqlite(SqliteConnection conn, CurrentTenant tenant) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options, tenant);
}
