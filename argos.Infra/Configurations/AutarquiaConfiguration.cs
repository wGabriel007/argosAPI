using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace argos.Infra.Configurations;

public sealed class AutarquiaConfiguration : IEntityTypeConfiguration<Autarquia>
{
    public const string TableName = "tb_autarquia";

    public void Configure(EntityTypeBuilder<Autarquia> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(x   => x.Id);
        builder.HasIndex(x => x.Cnpj).IsUnique();
        builder.Property(x => x.Id).HasColumnName("iId").ValueGeneratedOnAdd();
        builder.Property(x => x.Cnpj).HasColumnName("sCnpj").IsRequired().HasMaxLength(18);
        builder.Property(x => x.NomeFantasia).HasColumnName("sNomeFantasia").IsRequired().HasMaxLength(150);
        builder.Property(x => x.RazaoSocial).HasColumnName("sRazaoSocial").IsRequired().HasMaxLength(250);
        builder.Property(x => x.Telefone).HasColumnName("sTelefone").HasMaxLength(11);
        builder.Property(x => x.Email).HasColumnName("sEmail");
        builder.Property(x => x.Status).HasColumnName("iStatus");
        builder.Property(x => x.DataCadastro).HasColumnName("dtDataCadastro");
        builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");
    }
}
