using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sirva.Modules.Acesso.Application;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Endpoints;

public record CriarUsuarioComSenhaRequest(
    [Required, StringLength(100)] string Nome,
    Perfil Perfil,
    [Required, StringLength(50)] string Login,
    [Required, StringLength(128)] string Senha);

public record CriarUsuarioComPinRequest(
    [Required, StringLength(100)] string Nome,
    Perfil Perfil,
    [Required, StringLength(4)] string Pin);

public record DefinirPinRequest([Required, StringLength(4)] string Pin);

public record DefinirSenhaRequest([Required, StringLength(128)] string Senha);

public record UsuarioResponse(Guid Id, string Nome, Perfil Perfil, string? Login, bool TemPin, bool Ativo);

[ApiController]
[Authorize(Roles = nameof(Perfil.Gerente))]
[Route("api/usuarios")]
public class UsuariosController(UsuarioService service) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<UsuarioResponse>> Listar(CancellationToken cancellationToken)
    {
        var usuarios = await service.ListarAsync(User.ObterUnidadeId(), cancellationToken);
        return usuarios.Select(Mapear);
    }

    [HttpPost("com-senha")]
    public async Task<UsuarioResponse> CriarComSenha(
        CriarUsuarioComSenhaRequest request, CancellationToken cancellationToken) =>
        Mapear(await service.CriarComSenhaAsync(
            User.ObterUnidadeId(), request.Nome, request.Perfil, request.Login, request.Senha, cancellationToken));

    [HttpPost("com-pin")]
    public async Task<UsuarioResponse> CriarComPin(
        CriarUsuarioComPinRequest request, CancellationToken cancellationToken) =>
        Mapear(await service.CriarComPinAsync(
            User.ObterUnidadeId(), request.Nome, request.Perfil, request.Pin, cancellationToken));

    [HttpPut("{id:guid}/pin")]
    public async Task<IActionResult> DefinirPin(
        Guid id, DefinirPinRequest request, CancellationToken cancellationToken) =>
        Responder(await service.DefinirPinAsync(User.ObterUnidadeId(), id, request.Pin, cancellationToken));

    [HttpPut("{id:guid}/senha")]
    public async Task<IActionResult> DefinirSenha(
        Guid id, DefinirSenhaRequest request, CancellationToken cancellationToken) =>
        Responder(await service.DefinirSenhaAsync(User.ObterUnidadeId(), id, request.Senha, cancellationToken));

    [HttpPost("{id:guid}/ativar")]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken) =>
        Responder(await service.AtivarAsync(User.ObterUnidadeId(), id, cancellationToken));

    [HttpPost("{id:guid}/desativar")]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken) =>
        Responder(await service.DesativarAsync(
            User.ObterUnidadeId(), id, User.ObterUsuarioId(), cancellationToken));

    private IActionResult Responder(bool encontrado) => encontrado ? NoContent() : NotFound();

    private static UsuarioResponse Mapear(Usuario usuario) => new(
        usuario.Id, usuario.Nome, usuario.Perfil, usuario.Login, usuario.PinHash is not null, usuario.Ativo);
}