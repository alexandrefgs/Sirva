using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.IntegrationTests;

public class SirvaApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string Banco = "SirvaApiTests";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Sirva",
            $@"Server=.\SQLEXPRESS;Database={Banco};Trusted_Connection=True;TrustServerCertificate=True");
        builder.UseSetting("Jwt:Chave", "chave-usada-somente-nos-testes-automatizados");
    }

    public Task InitializeAsync() => NoBancoAsync(async contexto =>
    {
        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.MigrateAsync();
    });

    public Task LimparAsync() => NoBancoAsync(async contexto =>
    {
        await contexto.ConvitesAparelho.ExecuteDeleteAsync();
        await contexto.Aparelhos.ExecuteDeleteAsync();
        await contexto.Usuarios.ExecuteDeleteAsync();
        await contexto.Unidades.ExecuteDeleteAsync();
    });

    async Task IAsyncLifetime.DisposeAsync()
    {
        await NoBancoAsync(contexto => contexto.Database.EnsureDeletedAsync());
        await base.DisposeAsync();
    }

    private async Task NoBancoAsync(Func<AcessoDbContext, Task> acao)
    {
        await using var escopo = Services.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<AcessoDbContext>();

        if (contexto.Database.GetDbConnection().Database != Banco)
            throw new InvalidOperationException("Os testes não estão apontando para o banco de testes.");

        await acao(contexto);
    }
}