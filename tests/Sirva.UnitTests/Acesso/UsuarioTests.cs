using Sirva.Modules.Acesso.Domain;
using Sirva.Shared;

namespace Sirva.UnitTests.Acesso;

public class UsuarioTests
{
    private static readonly Guid UnidadeId = Guid.NewGuid();

    [Theory]
    [InlineData(Perfil.Gerente)]
    [InlineData(Perfil.Caixa)]
    public void CriarComSenha_PerfilPermitido_CriaUsuarioAtivo(Perfil perfil)
    {
        var usuario = Usuario.CriarComSenha(UnidadeId, " Ana ", perfil, " ANA.Silva ", "hash");

        Assert.Equal("Ana", usuario.Nome);
        Assert.Equal("ana.silva", usuario.Login);
        Assert.Equal(UnidadeId, usuario.UnidadeId);
        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.True(usuario.Ativo);
    }

    [Theory]
    [InlineData(Perfil.Garcom)]
    [InlineData(Perfil.Cozinha)]
    public void CriarComSenha_PerfilDePin_LancaErro(Perfil perfil)
    {
        Assert.Throws<DomainException>(() =>
            Usuario.CriarComSenha(UnidadeId, "Ana", perfil, "ana", "hash"));
    }

    [Theory]
    [InlineData(Perfil.Garcom)]
    [InlineData(Perfil.Cozinha)]
    public void CriarComPin_PerfilPermitido_CriaUsuarioSemSenha(Perfil perfil)
    {
        var usuario = Usuario.CriarComPin(UnidadeId, "João", perfil, "hash");

        Assert.Equal("hash", usuario.PinHash);
        Assert.Null(usuario.Login);
        Assert.Null(usuario.SenhaHash);
    }

    [Theory]
    [InlineData(Perfil.Gerente)]
    [InlineData(Perfil.Caixa)]
    public void CriarComPin_PerfilDeSenha_LancaErro(Perfil perfil)
    {
        Assert.Throws<DomainException>(() =>
            Usuario.CriarComPin(UnidadeId, "João", perfil, "hash"));
    }

    [Fact]
    public void DefinirPin_Gerente_GuardaPinDeAutorizacao()
    {
        var gerente = Usuario.CriarComSenha(UnidadeId, "Ana", Perfil.Gerente, "ana", "hash");

        gerente.DefinirPin("pin-hash");

        Assert.Equal("pin-hash", gerente.PinHash);
    }

    [Fact]
    public void DefinirPin_Caixa_LancaErro()
    {
        var caixa = Usuario.CriarComSenha(UnidadeId, "Bia", Perfil.Caixa, "bia", "hash");

        Assert.Throws<DomainException>(() => caixa.DefinirPin("pin-hash"));
    }

    [Fact]
    public void Criar_SemUnidade_LancaErro()
    {
        Assert.Throws<DomainException>(() =>
            Usuario.CriarComPin(Guid.Empty, "João", Perfil.Garcom, "hash"));
    }

    [Fact]
    public void Desativar_UsuarioAtivo_FicaInativo()
    {
        var usuario = Usuario.CriarComPin(UnidadeId, "João", Perfil.Garcom, "hash");

        usuario.Desativar();

        Assert.False(usuario.Ativo);
    }
}