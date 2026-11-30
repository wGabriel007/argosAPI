using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace argos.Infra.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public const string TableName = "tb_usuario";

    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(x   => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.Id).HasColumnName("iId").ValueGeneratedOnAdd();
        builder.Property(x => x.Nome).HasColumnName("sNome").IsRequired().HasMaxLength(150);
        builder.Property(x => x.Email).HasColumnName("sEmail").IsRequired().HasMaxLength(254);
        builder.Property(x => x.Perfil).HasColumnName("iPerfil");
        builder.Property(x => x.Status).HasColumnName("iStatus");
        builder.Property(x => x.SenhaHash).HasColumnName("sSenha").IsRequired();
        builder.Property(x => x.DataCadastro).HasColumnName("dtDataCadastro");
        builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");
    }
}
