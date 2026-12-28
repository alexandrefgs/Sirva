using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sirva.Modules.Acesso.Application;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Endpoints;

public record LoginRequest(
    [Required, StringLength(50)] string Login,
    [Required, StringLength(128)] string Senha);

public record LoginPinRequest(Guid UsuarioId, [Required, StringLength(4)] string Pin);

public record LoginResponse(string Token, DateTimeOffset ExpiraEm);

public record FuncionarioResponse(Guid Id, string Nome, Perfil Perfil);

public record UsuarioLogadoResponse(string Id, string Nome, string Perfil, string UnidadeId);

[ApiController]
[Route("api/auth")]
public class AuthController(
    LoginService login,
    AparelhoService aparelhos,
    UsuarioService usuarios) : ControllerBase
{
    public const string HeaderAparelho = "X-Aparelho";

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Entrar(LoginRequest request, CancellationToken cancellationToken) =>
        Responder(await login.EntrarAsync(request.Login, request.Senha, cancellationToken));

    [AllowAnonymous]
    [HttpGet("funcionarios")]
    public async Task<IActionResult> ListarFuncionarios(
        [FromHeader(Name = HeaderAparelho)] string? tokenAparelho, CancellationToken cancellationToken)
    {
        var aparelho = await aparelhos.IdentificarAsync(tokenAparelho, cancellationToken);

        if (aparelho is null)
            return AparelhoNaoRegistrado();

        var funcionarios = await usuarios.ListarParaPinAsync(aparelho.UnidadeId, cancellationToken);
        return Ok(funcionarios.Select(f => new FuncionarioResponse(f.Id, f.Nome, f.Perfil)));
    }

    [AllowAnonymous]
    [HttpPost("pin")]
    public async Task<IActionResult> EntrarComPin(
        [FromHeader(Name = HeaderAparelho)] string? tokenAparelho,
        LoginPinRequest request,
        CancellationToken cancellationToken)
    {
        var aparelho = await aparelhos.IdentificarAsync(tokenAparelho, cancellationToken);

        return aparelho is null
            ? AparelhoNaoRegistrado()
            : Responder(await login.EntrarComPinAsync(
                aparelho, request.UsuarioId, request.Pin, cancellationToken));
    }

    [HttpGet("eu")]
    public UsuarioLogadoResponse Eu() => new(
        User.FindFirstValue("sub")!,
        User.FindFirstValue("name")!,
        User.FindFirstValue("role")!,
        User.FindFirstValue(TokenService.ClaimUnidade)!);

    private ObjectResult AparelhoNaoRegistrado() =>
        Problem("Aparelho não registrado.", statusCode: StatusCodes.Status401Unauthorized);

    private ObjectResult Responder(ResultadoLogin resultado) => resultado.Status switch
    {
        StatusLogin.Sucesso => Ok(new LoginResponse(resultado.Token!.Token, resultado.Token.ExpiraEm)),
        StatusLogin.Bloqueado => Problem(
            "Muitas tentativas. Tente novamente em alguns minutos.",
            statusCode: StatusCodes.Status423Locked),
        _ => Problem("Credenciais inválidas.", statusCode: StatusCodes.Status401Unauthorized)
    };
}