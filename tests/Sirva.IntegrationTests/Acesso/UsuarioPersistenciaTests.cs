using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.IntegrationTests.Acesso;

public class UsuarioPersistenciaTests(AcessoDbFixture fixture) : IClassFixture<AcessoDbFixture>
{
    [Fact]
    public async Task Salvar_UsuarioValido_PodeSerLido()
    {
        var unidade = await CriarUnidadeAsync();
        var usuario = Usuario.CriarComSenha(unidade.Id, "Ana", Perfil.Gerente, "ana", "hash");

        await SalvarAsync(usuario);

        await using var contexto = fixture.CriarContexto();
        var salvo = await contexto.Usuarios.SingleAsync(u => u.Id == usuario.Id);

        Assert.Equal("Ana", salvo.Nome);
        Assert.Equal("ana", salvo.Login);
        Assert.Equal(Perfil.Gerente, salvo.Perfil);
        Assert.True(salvo.Ativo);
    }

    [Fact]
    public async Task Salvar_LoginRepetidoNaMesmaUnidade_LancaErro()
    {
        var unidade = await CriarUnidadeAsync();
        await SalvarAsync(Usuario.CriarComSenha(unidade.Id, "Ana", Perfil.Gerente, "ana", "hash"));

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            SalvarAsync(Usuario.CriarComSenha(unidade.Id, "Outra Ana", Perfil.Caixa, "ana", "hash")));
    }

    [Fact]
    public async Task Salvar_LoginRepetidoEmOutraUnidade_Permite()
    {
        var matriz = await CriarUnidadeAsync();
        var filial = await CriarUnidadeAsync();

        await SalvarAsync(Usuario.CriarComSenha(matriz.Id, "Ana", Perfil.Gerente, "ana", "hash"));
        await SalvarAsync(Usuario.CriarComSenha(filial.Id, "Ana", Perfil.Gerente, "ana", "hash"));

        await using var contexto = fixture.CriarContexto();
        var total = await contexto.Usuarios
            .CountAsync(u => u.UnidadeId == matriz.Id || u.UnidadeId == filial.Id);

        Assert.Equal(2, total);
    }

    [Fact]
    public async Task Salvar_VariosGarconsSemLogin_Permite()
    {
        var unidade = await CriarUnidadeAsync();

        await SalvarAsync(Usuario.CriarComPin(unidade.Id, "João", Perfil.Garcom, "hash"));
        await SalvarAsync(Usuario.CriarComPin(unidade.Id, "Pedro", Perfil.Garcom, "hash"));

        await using var contexto = fixture.CriarContexto();
        var total = await contexto.Usuarios.CountAsync(u => u.UnidadeId == unidade.Id);

        Assert.Equal(2, total);
    }

    private async Task<Unidade> CriarUnidadeAsync()
    {
        var unidade = new Unidade("Unidade de teste");

        await using var contexto = fixture.CriarContexto();
        contexto.Unidades.Add(unidade);
        await contexto.SaveChangesAsync();

        return unidade;
    }

    private async Task SalvarAsync(Usuario usuario)
    {
        await using var contexto = fixture.CriarContexto();
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
    }
}