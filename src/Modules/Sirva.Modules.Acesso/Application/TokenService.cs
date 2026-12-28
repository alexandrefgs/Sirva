using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Application;

public record TokenGerado(string Token, DateTimeOffset ExpiraEm);

public class TokenService
{
    public const string Emissor = "sirva";
    public const string ClaimUnidade = "unidade_id";
    public const string ClaimAparelho = "aparelho_id";
    public static readonly TimeSpan Duracao = TimeSpan.FromHours(12);

    private readonly SymmetricSecurityKey _chave;
    private readonly TimeProvider _relogio;

    public TokenService(string chave, TimeProvider relogio)
    {
        if (Encoding.UTF8.GetByteCount(chave) < 32)
            throw new InvalidOperationException("A configuração 'Jwt:Chave' deve ter pelo menos 32 bytes.");

        _chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
        _relogio = relogio;
    }

    public TokenValidationParameters ParametrosDeValidacao => new()
    {
        ValidIssuer = Emissor,
        ValidAudience = Emissor,
        IssuerSigningKey = _chave,
        NameClaimType = "name",
        RoleClaimType = "role"
    };

    public TokenGerado Gerar(Usuario usuario, Guid? aparelhoId = null)
    {
        List<Claim> claims =
        [
            new("sub", usuario.Id.ToString()),
            new("name", usuario.Nome),
            new("role", usuario.Perfil.ToString()),
            new(ClaimUnidade, usuario.UnidadeId.ToString())
        ];

        if (aparelhoId is not null)
            claims.Add(new Claim(ClaimAparelho, aparelhoId.Value.ToString()));

        var agora = _relogio.GetUtcNow();
        var expiraEm = agora.Add(Duracao);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Emissor,
            Audience = Emissor,
            IssuedAt = agora.UtcDateTime,
            NotBefore = agora.UtcDateTime,
            Expires = expiraEm.UtcDateTime,
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = new SigningCredentials(_chave, SecurityAlgorithms.HmacSha256)
        });

        return new TokenGerado(token, expiraEm);
    }
}