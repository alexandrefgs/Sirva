using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Sirva.Modules.Acesso.Application;
using Sirva.Modules.Acesso.Domain;
using Sirva.Modules.Acesso.Endpoints;

namespace Sirva.IntegrationTests.Acesso;

[Collection("Api")]
public class FuncionariosEAparelhosTests(SirvaApiFactory factory)
    : IClassFixture<SirvaApiFactory>, IAsyncLifetime
{
    private const string Senha = "senha-segura";
    private const string Pin = "0412";

    private readonly HttpClient _gerente = factory.CreateClient();
    private readonly HttpClient _aparelho = factory.CreateClient();

    public async Task InitializeAsync()
    {
        await factory.LimparAsync();
        await _gerente.PostAsJsonAsync("/api/configuracao-inicial",
            new ConfiguracaoInicialRequest("Restaurante Teste", "Ana", "ana", Senha));
        await EntrarComSenhaAsync(_gerente, "ana");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CriarGarcom_DadosValidos_ApareceNaLista()
    {
        var garcom = await CriarGarcomAsync();

        var usuarios = await _gerente.GetFromJsonAsync<List<UsuarioResponse>>("/api/usuarios");

        var salvo = Assert.Single(usuarios!, u => u.Id == garcom.Id);
        Assert.Equal(Perfil.Garcom, salvo.Perfil);
        Assert.True(salvo.TemPin);
    }

    [Fact]
    public async Task CriarCaixa_LoginRepetido_RetornaErro()
    {
        var resposta = await CriarCaixaAsync("ANA");

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task ListarUsuarios_ComoCaixa_RetornaProibido()
    {
        (await CriarCaixaAsync("bia")).EnsureSuccessStatusCode();
        var caixa = factory.CreateClient();
        await EntrarComSenhaAsync(caixa, "bia");

        var resposta = await caixa.GetAsync("/api/usuarios");

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task EntrarComPin_AparelhoRegistrado_PermiteAcesso()
    {
        await RegistrarAparelhoAsync();
        var garcom = await CriarGarcomAsync();

        await EntrarComPinAsync(garcom.Id);
        var usuario = await _aparelho.GetFromJsonAsync<UsuarioLogadoResponse>("/api/auth/eu");

        Assert.Equal("João", usuario!.Nome);
        Assert.Equal("Garcom", usuario.Perfil);
    }

    [Fact]
    public async Task EntrarComPin_AparelhoNaoRegistrado_RetornaNaoAutorizado()
    {
        var garcom = await CriarGarcomAsync();

        var resposta = await _aparelho.PostAsJsonAsync("/api/auth/pin", new LoginPinRequest(garcom.Id, Pin));

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task RegistrarAparelho_CodigoJaUsado_RetornaErro()
    {
        var codigo = await GerarCodigoAsync();
        var primeira = await _aparelho.PostAsJsonAsync(
            "/api/aparelhos/registrar", new RegistrarAparelhoRequest(codigo));

        var segunda = await _aparelho.PostAsJsonAsync(
            "/api/aparelhos/registrar", new RegistrarAparelhoRequest(codigo));

        Assert.Equal(HttpStatusCode.OK, primeira.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, segunda.StatusCode);
    }

    [Fact]
    public async Task RevogarAparelho_ComGarcomLogado_EncerraSessao()
    {
        var aparelho = await RegistrarAparelhoAsync();
        var garcom = await CriarGarcomAsync();
        await EntrarComPinAsync(garcom.Id);

        (await _gerente.DeleteAsync($"/api/aparelhos/{aparelho.Id}")).EnsureSuccessStatusCode();
        var resposta = await _aparelho.GetAsync("/api/auth/eu");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task DesativarGarcom_ComSessaoAberta_EncerraSessao()
    {
        await RegistrarAparelhoAsync();
        var garcom = await CriarGarcomAsync();
        await EntrarComPinAsync(garcom.Id);

        (await _gerente.PostAsync($"/api/usuarios/{garcom.Id}/desativar", null)).EnsureSuccessStatusCode();
        var resposta = await _aparelho.GetAsync("/api/auth/eu");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task DesativarGerente_ProprioUsuario_RetornaErro()
    {
        var eu = await _gerente.GetFromJsonAsync<UsuarioLogadoResponse>("/api/auth/eu");

        var resposta = await _gerente.PostAsync($"/api/usuarios/{eu!.Id}/desativar", null);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    private async Task<UsuarioResponse> CriarGarcomAsync()
    {
        var resposta = await _gerente.PostAsJsonAsync("/api/usuarios/com-pin",
            new CriarUsuarioComPinRequest("João", Perfil.Garcom, Pin));
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<UsuarioResponse>())!;
    }

    private Task<HttpResponseMessage> CriarCaixaAsync(string login) =>
        _gerente.PostAsJsonAsync("/api/usuarios/com-senha",
            new CriarUsuarioComSenhaRequest("Bia", Perfil.Caixa, login, Senha));

    private async Task<string> GerarCodigoAsync()
    {
        var resposta = await _gerente.PostAsJsonAsync(
            "/api/aparelhos/convites", new ConvidarAparelhoRequest("Celular 1"));
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<ConviteGerado>())!.Codigo;
    }

    private async Task<AparelhoRegistrado> RegistrarAparelhoAsync()
    {
        var resposta = await _aparelho.PostAsJsonAsync(
            "/api/aparelhos/registrar", new RegistrarAparelhoRequest(await GerarCodigoAsync()));
        resposta.EnsureSuccessStatusCode();
        var aparelho = (await resposta.Content.ReadFromJsonAsync<AparelhoRegistrado>())!;
        _aparelho.DefaultRequestHeaders.Add(AuthController.HeaderAparelho, aparelho.Token);
        return aparelho;
    }

    private async Task EntrarComPinAsync(Guid usuarioId) =>
        await UsarTokenAsync(_aparelho,
            await _aparelho.PostAsJsonAsync("/api/auth/pin", new LoginPinRequest(usuarioId, Pin)));

    private static async Task EntrarComSenhaAsync(HttpClient cliente, string login) =>
        await UsarTokenAsync(cliente,
            await cliente.PostAsJsonAsync("/api/auth/login", new LoginRequest(login, Senha)));

    private static async Task UsarTokenAsync(HttpClient cliente, HttpResponseMessage resposta)
    {
        resposta.EnsureSuccessStatusCode();
        var login = await resposta.Content.ReadFromJsonAsync<LoginResponse>();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
    }
}