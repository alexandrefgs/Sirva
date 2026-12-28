using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.Modules.Acesso.Endpoints;

public static class ValidacaoDeSessao
{
    public static async Task ValidarAsync(TokenValidatedContext context)
    {
        var contexto = context.HttpContext.RequestServices.GetRequiredService<AcessoDbContext>();
        var cancellationToken = context.HttpContext.RequestAborted;
        var usuarioId = context.Principal!.ObterUsuarioId();
        var aparelhoId = context.Principal!.ObterAparelhoId();

        var usuarioAtivo = await contexto.Usuarios
            .AnyAsync(u => u.Id == usuarioId && u.Ativo, cancellationToken);

        var aparelhoAtivo = aparelhoId is null || await contexto.Aparelhos
            .AnyAsync(a => a.Id == aparelhoId && a.Ativo, cancellationToken);

        if (!usuarioAtivo || !aparelhoAtivo)
            context.Fail("Sessão encerrada.");
    }
}