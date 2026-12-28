using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Infrastructure;

public class AcessoDbContext(DbContextOptions<AcessoDbContext> options) : DbContext(options)
{
    public const string Schema = "acesso";

    public DbSet<Unidade> Unidades => Set<Unidade>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Aparelho> Aparelhos => Set<Aparelho>();
    public DbSet<ConviteAparelho> ConvitesAparelho => Set<ConviteAparelho>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AcessoDbContext).Assembly);
    }
}