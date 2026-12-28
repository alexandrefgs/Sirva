using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Infrastructure;

public class AparelhoConfiguration : IEntityTypeConfiguration<Aparelho>
{
    public void Configure(EntityTypeBuilder<Aparelho> builder)
    {
        builder.ToTable("Aparelhos");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Nome).HasMaxLength(100).IsRequired();
        builder.Property(a => a.TokenHash).HasMaxLength(64).IsRequired();
        builder.HasIndex(a => a.TokenHash).IsUnique();

        builder.HasOne<Unidade>()
            .WithMany()
            .HasForeignKey(a => a.UnidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}