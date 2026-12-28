using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sirva.Modules.Acesso.Application;

namespace Sirva.Modules.Acesso.Endpoints;

public record ConfiguracaoInicialRequest(
    [Required, StringLength(100)] string Restaurante,
    [Required, StringLength(100)] string NomeGerente,
    [Required, StringLength(50)] string Login,
    [Required, StringLength(128)] string Senha);

public record ConfiguracaoInicialResponse(bool Concluida);

[ApiController]
[AllowAnonymous]
[Route("api/configuracao-inicial")]
public class ConfiguracaoInicialController(ConfiguracaoInicialService service) : ControllerBase
{
    [HttpGet]
    public async Task<ConfiguracaoInicialResponse> Consultar(CancellationToken cancellationToken) =>
        new(await service.FoiConcluidaAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Concluir(
        ConfiguracaoInicialRequest request, CancellationToken cancellationToken)
    {
        var concluiu = await service.ConcluirAsync(
            request.Restaurante, request.NomeGerente, request.Login, request.Senha, cancellationToken);

        return concluiu
            ? NoContent()
            : Problem("A configuração inicial já foi concluída.", statusCode: StatusCodes.Status409Conflict);
    }
}