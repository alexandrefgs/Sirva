using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sirva.Modules.Acesso.Application;

namespace Sirva.Modules.Acesso.Endpoints;

public record LoginRequest(
    [Required, StringLength(50)] string Login,
    [Required, StringLength(128)] string Senha);

public record LoginResponse(string Token, DateTimeOffset ExpiraEm);

public record UsuarioLogadoResponse(string Id, string Nome, string Perfil, string UnidadeId);

[ApiController]
[Route("api/auth")]
public class AuthController(LoginService service) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Entrar(LoginRequest request, CancellationToken cancellationToken)
    {
        var resultado = await service.EntrarAsync(request.Login, request.Senha, cancellationToken);

        return resultado.Status switch
        {
            StatusLogin.Sucesso => Ok(new LoginResponse(resultado.Token!.Token, resultado.Token.ExpiraEm)),
            StatusLogin.Bloqueado => Problem(
                "Muitas tentativas. Tente novamente em alguns minutos.",
                statusCode: StatusCodes.Status423Locked),
            _ => Problem("Usuário ou senha inválidos.", statusCode: StatusCodes.Status401Unauthorized)
        };
    }

    [HttpGet("eu")]
    public UsuarioLogadoResponse Eu() => new(
        User.FindFirstValue("sub")!,
        User.FindFirstValue("name")!,
        User.FindFirstValue("role")!,
        User.FindFirstValue(TokenService.ClaimUnidade)!);
}