using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Domain;
using Sirva.Modules.Acesso.Infrastructure;
using Sirva.Shared;

namespace Sirva.Modules.Acesso.Application;

public class UsuarioService(AcessoDbContext contexto, SenhaHasher hasher)
{
    public Task<List<Usuario>> ListarAsync(Guid unidadeId, CancellationToken cancellationToken) =>
        contexto.Usuarios
            .Where(u => u.UnidadeId == unidadeId)
            .OrderBy(u => u.Nome)
            .ToListAsync(cancellationToken);

    public Task<List<Usuario>> ListarParaPinAsync(Guid unidadeId, CancellationToken cancellationToken) =>
        contexto.Usuarios
            .Where(u => u.UnidadeId == unidadeId
                && u.Ativo
                && (u.Perfil == Perfil.Garcom || u.Perfil == Perfil.Cozinha))
            .OrderBy(u => u.Nome)
            .ToListAsync(cancellationToken);

    public async Task<Usuario> CriarComSenhaAsync(
        Guid unidadeId, string nome, Perfil perfil, string login, string senha, CancellationToken cancellationToken)
    {
        var usuario = Usuario.CriarComSenha(unidadeId, nome, perfil, login, hasher.Gerar(senha));

        if (await contexto.Usuarios.AnyAsync(
                u => u.UnidadeId == unidadeId && u.Login == usuario.Login, cancellationToken))
            throw new DomainException("Já existe um usuário com este login.");

        return await SalvarNovoAsync(usuario, cancellationToken);
    }

    public Task<Usuario> CriarComPinAsync(
        Guid unidadeId, string nome, Perfil perfil, string pin, CancellationToken cancellationToken) =>
        SalvarNovoAsync(
            Usuario.CriarComPin(unidadeId, nome, perfil, hasher.GerarPin(pin)), cancellationToken);

    public Task<bool> DefinirPinAsync(Guid unidadeId, Guid id, string pin, CancellationToken cancellationToken) =>
        AlterarAsync(unidadeId, id, u => u.DefinirPin(hasher.GerarPin(pin)), cancellationToken);

    public Task<bool> DefinirSenhaAsync(Guid unidadeId, Guid id, string senha, CancellationToken cancellationToken) =>
        AlterarAsync(unidadeId, id, u => u.DefinirSenha(hasher.Gerar(senha)), cancellationToken);

    public Task<bool> AtivarAsync(Guid unidadeId, Guid id, CancellationToken cancellationToken) =>
        AlterarAsync(unidadeId, id, u => u.Ativar(), cancellationToken);

    public Task<bool> DesativarAsync(
        Guid unidadeId, Guid id, Guid solicitanteId, CancellationToken cancellationToken)
    {
        if (id == solicitanteId)
            throw new DomainException("Você não pode desativar o próprio usuário.");

        return AlterarAsync(unidadeId, id, u => u.Desativar(), cancellationToken);
    }

    private async Task<Usuario> SalvarNovoAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync(cancellationToken);
        return usuario;
    }

    private async Task<bool> AlterarAsync(
        Guid unidadeId, Guid id, Action<Usuario> alteracao, CancellationToken cancellationToken)
    {
        var usuario = await contexto.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id && u.UnidadeId == unidadeId, cancellationToken);

        if (usuario is null)
            return false;

        alteracao(usuario);
        await contexto.SaveChangesAsync(cancellationToken);
        return true;
    }
}