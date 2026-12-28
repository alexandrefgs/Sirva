using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.IntegrationTests.Acesso;

public class AcessoDbFixture : IAsyncLifetime
{
    private const string ConnectionString =
        @"Server=.\SQLEXPRESS;Database=SirvaTests;Trusted_Connection=True;TrustServerCertificate=True";

    public AcessoDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AcessoDbContext>()
            .UseSqlServer(ConnectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", AcessoDbContext.Schema))
            .Options;

        return new AcessoDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var contexto = CriarContexto();
        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var contexto = CriarContexto();
        await contexto.Database.EnsureDeletedAsync();
    }
}