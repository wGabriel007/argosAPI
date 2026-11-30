using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace argos.Infra.Configurations;

public sealed class ControleConfiguration : IEntityTypeConfiguration<Controle>
{
    public const string TableName = "tb_controle";

    public void Configure(EntityTypeBuilder<Controle> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(x   => x.Id);
        builder.HasIndex(x => x.AutarquiaId).IsUnique();
        builder.Property(x => x.Id).HasColumnName("iId").ValueGeneratedOnAdd();
        builder.Property(x => x.AutarquiaId).HasColumnName("iAutarquiaId");
        builder.Property(x => x.UsuarioId).HasColumnName("iUsuarioId");
        builder.Property(x => x.Sei).HasColumnName("sSei").IsRequired().HasMaxLength(25);
        builder.Property(x => x.DataInicio).HasColumnName("dtDataInicio");
        builder.Property(x => x.DataPrevista).HasColumnName("dtDataFinalPrevista");
        builder.Property(x => x.DataFinal).HasColumnName("dtDataFinal");
        builder.Property(x => x.DataCadastro).HasColumnName("dtDataCadastro");
        builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");

        builder.HasOne(x => x.Autarquia).WithMany().HasForeignKey(x => x.AutarquiaId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
