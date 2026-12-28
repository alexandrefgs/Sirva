using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Sirva.Modules.Acesso.Endpoints;

namespace Sirva.IntegrationTests.Acesso;

[Collection("Api")]
public class LoginTests(SirvaApiFactory factory) : IClassFixture<SirvaApiFactory>, IAsyncLifetime
{
    private const string Senha = "senha-segura";

    private readonly HttpClient _client = factory.CreateClient();

    public Task InitializeAsync() => factory.LimparAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task ConfiguracaoInicial_AntesEDepois_MudaDeEstado()
    {
        Assert.False(await ConfiguracaoConcluidaAsync());

        var resposta = await ConfigurarAsync();

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.True(await ConfiguracaoConcluidaAsync());
    }

    [Fact]
    public async Task ConfiguracaoInicial_SegundaVez_RetornaConflito()
    {
        await ConfigurarAsync();

        var resposta = await ConfigurarAsync();

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task ConfiguracaoInicial_SenhaCurta_RetornaErroENaoConclui()
    {
        var resposta = await ConfigurarAsync("1234567");

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.False(await ConfiguracaoConcluidaAsync());
    }

    [Fact]
    public async Task Login_SenhaCorreta_PermiteAcessarRotaProtegida()
    {
        await ConfigurarAsync();

        var resposta = await EntrarAsync(Senha);
        var login = await resposta.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        var usuario = await _client.GetFromJsonAsync<UsuarioLogadoResponse>("/api/auth/eu");

        Assert.Equal("Ana", usuario!.Nome);
        Assert.Equal("Gerente", usuario.Perfil);
    }

    [Fact]
    public async Task Login_SenhaErrada_RetornaNaoAutorizado()
    {
        await ConfigurarAsync();

        var resposta = await EntrarAsync("senha-errada");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Login_CincoSenhasErradas_BloqueiaMesmoComSenhaCorreta()
    {
        await ConfigurarAsync();

        for (var i = 0; i < 5; i++)
            await EntrarAsync("senha-errada");

        var resposta = await EntrarAsync(Senha);

        Assert.Equal(HttpStatusCode.Locked, resposta.StatusCode);
    }

    [Fact]
    public async Task RotaProtegida_SemToken_RetornaNaoAutorizado()
    {
        var resposta = await _client.GetAsync("/api/auth/eu");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    private Task<HttpResponseMessage> ConfigurarAsync(string senha = Senha) =>
        _client.PostAsJsonAsync("/api/configuracao-inicial",
            new ConfiguracaoInicialRequest("Restaurante Teste", "Ana", "ana", senha));

    private Task<HttpResponseMessage> EntrarAsync(string senha) =>
        _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("ana", senha));

    private async Task<bool> ConfiguracaoConcluidaAsync()
    {
        var resposta = await _client.GetFromJsonAsync<ConfiguracaoInicialResponse>("/api/configuracao-inicial");
        return resposta!.Concluida;
    }
}