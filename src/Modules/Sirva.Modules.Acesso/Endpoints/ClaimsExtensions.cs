using System.Security.Claims;
using Sirva.Modules.Acesso.Application;

namespace Sirva.Modules.Acesso.Endpoints;

public static class ClaimsExtensions
{
    public static Guid ObterUsuarioId(this ClaimsPrincipal usuario) =>
        Guid.Parse(usuario.FindFirstValue("sub")!);

    public static Guid ObterUnidadeId(this ClaimsPrincipal usuario) =>
        Guid.Parse(usuario.FindFirstValue(TokenService.ClaimUnidade)!);

    public static Guid? ObterAparelhoId(this ClaimsPrincipal usuario) =>
        Guid.TryParse(usuario.FindFirstValue(TokenService.ClaimAparelho), out var id) ? id : null;
}