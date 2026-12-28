using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Infrastructure;

public class ConviteAparelhoConfiguration : IEntityTypeConfiguration<ConviteAparelho>
{
    public void Configure(EntityTypeBuilder<ConviteAparelho> builder)
    {
        builder.ToTable("ConvitesAparelho");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.NomeAparelho).HasMaxLength(100).IsRequired();
        builder.Property(c => c.CodigoHash).HasMaxLength(64).IsRequired();
        builder.Property(c => c.UsadoEm).IsConcurrencyToken();
        builder.HasIndex(c => c.CodigoHash).IsUnique();

        builder.HasOne<Unidade>()
            .WithMany()
            .HasForeignKey(c => c.UnidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}