using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sirva.Modules.Acesso.Application;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Endpoints;

public record ConvidarAparelhoRequest([Required, StringLength(100)] string Nome);

public record RegistrarAparelhoRequest([Required, StringLength(64)] string Codigo);

public record AparelhoResponse(Guid Id, string Nome, DateTimeOffset RegistradoEm);

[ApiController]
[Authorize(Roles = nameof(Perfil.Gerente))]
[Route("api/aparelhos")]
public class AparelhosController(AparelhoService service) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<AparelhoResponse>> Listar(CancellationToken cancellationToken)
    {
        var aparelhos = await service.ListarAsync(User.ObterUnidadeId(), cancellationToken);
        return aparelhos.Select(a => new AparelhoResponse(a.Id, a.Nome, a.RegistradoEm));
    }

    [HttpPost("convites")]
    public Task<ConviteGerado> Convidar(
        ConvidarAparelhoRequest request, CancellationToken cancellationToken) =>
        service.ConvidarAsync(User.ObterUnidadeId(), request.Nome, cancellationToken);

    [AllowAnonymous]
    [HttpPost("registrar")]
    public Task<AparelhoRegistrado> Registrar(
        RegistrarAparelhoRequest request, CancellationToken cancellationToken) =>
        service.RegistrarAsync(request.Codigo, cancellationToken);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Revogar(Guid id, CancellationToken cancellationToken) =>
        await service.RevogarAsync(User.ObterUnidadeId(), id, cancellationToken) ? NoContent() : NotFound();
}