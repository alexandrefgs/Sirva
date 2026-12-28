using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sirva.Modules.Acesso.Application;
using Sirva.Modules.Acesso.Endpoints;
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

        var chave = configuration["Jwt:Chave"]
            ?? throw new InvalidOperationException("Configuração 'Jwt:Chave' não encontrada.");

        var tokens = new TokenService(chave, TimeProvider.System);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(tokens);
        services.AddSingleton<SenhaHasher>();
        services.AddScoped<LoginService>();
        services.AddScoped<UsuarioService>();
        services.AddScoped<AparelhoService>();
        services.AddScoped<ConfiguracaoInicialService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = tokens.ParametrosDeValidacao;
                options.Events = new JwtBearerEvents { OnTokenValidated = ValidacaoDeSessao.ValidarAsync };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        return services;
    }
}