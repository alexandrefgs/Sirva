using System.Data;
using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Domain;
using Sirva.Modules.Acesso.Infrastructure;

namespace Sirva.Modules.Acesso.Application;

public class ConfiguracaoInicialService(AcessoDbContext contexto, SenhaHasher hasher)
{
    public Task<bool> FoiConcluidaAsync(CancellationToken cancellationToken) =>
        contexto.Unidades.AnyAsync(cancellationToken);

    public async Task<bool> ConcluirAsync(
        string restaurante,
        string nomeGerente,
        string login,
        string senha,
        CancellationToken cancellationToken)
    {
        await using var transacao = await contexto.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        if (await FoiConcluidaAsync(cancellationToken))
            return false;

        var unidade = new Unidade(restaurante);
        var gerente = Usuario.CriarComSenha(
            unidade.Id, nomeGerente, Perfil.Gerente, login, hasher.Gerar(senha));

        contexto.Unidades.Add(unidade);
        contexto.Usuarios.Add(gerente);
        await contexto.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);

        return true;
    }
}