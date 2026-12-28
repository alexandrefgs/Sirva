using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sirva.Modules.Acesso.Domain;

namespace Sirva.Modules.Acesso.Infrastructure;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();
        builder.Property(u => u.Nome).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Perfil).HasConversion<string>().HasMaxLength(20);
        builder.Property(u => u.Login).HasMaxLength(50);
        builder.Property(u => u.SenhaHash).HasMaxLength(256);
        builder.Property(u => u.PinHash).HasMaxLength(256);

        builder.HasIndex(u => new { u.UnidadeId, u.Login })
            .IsUnique()
            .HasFilter("[Login] IS NOT NULL");

        builder.HasOne<Unidade>()
            .WithMany()
            .HasForeignKey(u => u.UnidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}