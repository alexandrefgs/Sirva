using Sirva.Modules.Acesso.Domain;
using Sirva.Shared;

namespace Sirva.UnitTests.Acesso;

public class UnidadeTests
{
    [Fact]
    public void Criar_NomeValido_CriaUnidadeAtiva()
    {
        var unidade = new Unidade(" Matriz ");

        Assert.Equal("Matriz", unidade.Nome);
        Assert.True(unidade.Ativa);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_NomeVazio_LancaErro(string nome)
    {
        Assert.Throws<DomainException>(() => new Unidade(nome));
    }
}