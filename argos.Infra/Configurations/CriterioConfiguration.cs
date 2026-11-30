using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace argos.Infra.Configurations;

public sealed class CriterioConfiguration : IEntityTypeConfiguration<Criterio>
{
    public const string TableName = "tb_criterio";

    public void Configure(EntityTypeBuilder<Criterio> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(x   => x.Id);
        builder.Property(x => x.Id).HasColumnName("iId").ValueGeneratedOnAdd();
        builder.Property(x => x.Nome).HasColumnName("sNome").IsRequired().HasMaxLength(150);
        builder.Property(x => x.Tipo).HasColumnName("iTipo");
        builder.Property(x => x.Responsavel).HasColumnName("sResponsavel").IsRequired().HasMaxLength(150);
        builder.Property(x => x.Status).HasColumnName("iStatus");
        builder.Property(x => x.DataCadastro).HasColumnName("dtDataCadastro");
        builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");
    }
}
