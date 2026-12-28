using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.Modules.Acesso;

public static class AcessoModule
{
    public static IServiceCollection AddAcessoModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Sirva")
            ?? throw new InvalidOperationException("Connection string 'Sirva' não configurada.");

        services.AddDbContext<AcessoDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", AcessoDbContext.Schema)));

        return services;
    }
}