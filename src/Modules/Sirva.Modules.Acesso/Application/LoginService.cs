using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.Modules.Acesso.Application;

public enum StatusLogin
{
    Sucesso,
    CredenciaisInvalidas,
    Bloqueado
}

public record ResultadoLogin(StatusLogin Status, TokenGerado? Token = null);

public class LoginService(
    AcessoDbContext contexto,
    SenhaHasher hasher,
    TokenService tokens,
    TimeProvider relogio)
{
    public async Task<ResultadoLogin> EntrarAsync(string login, string senha, CancellationToken cancellationToken)
    {
        var loginNormalizado = login.Trim().ToLowerInvariant();
        var usuario = await contexto.Usuarios
            .FirstOrDefaultAsync(u => u.Login == loginNormalizado && u.Ativo, cancellationToken);

        if (usuario?.SenhaHash is null)
            return new ResultadoLogin(StatusLogin.CredenciaisInvalidas);

        var agora = relogio.GetUtcNow();

        if (usuario.EstaBloqueado(agora))
            return new ResultadoLogin(StatusLogin.Bloqueado);

        if (!hasher.Conferir(usuario.SenhaHash, senha))
        {
            usuario.RegistrarFalhaLogin(agora);
            await contexto.SaveChangesAsync(cancellationToken);

            return new ResultadoLogin(usuario.EstaBloqueado(agora)
                ? StatusLogin.Bloqueado
                : StatusLogin.CredenciaisInvalidas);
        }

        usuario.RegistrarLogin();
        await contexto.SaveChangesAsync(cancellationToken);

        return new ResultadoLogin(StatusLogin.Sucesso, tokens.Gerar(usuario));
    }
}