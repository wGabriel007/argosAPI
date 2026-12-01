using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace argos.Infra.Configurations;

public sealed class AutarquiaCriterioConfiguration : IEntityTypeConfiguration<AutarquiaCriterio>
{
    public const string TableName = "tb_autarquia_criterio";

    public void Configure(EntityTypeBuilder<AutarquiaCriterio> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(x   => x.Id);
        builder.HasIndex(x => new { x.AutarquiaId, x.CriterioId }).IsUnique();
        builder.Property(x => x.Id).HasColumnName("iId").ValueGeneratedOnAdd();
        builder.Property(x => x.AutarquiaId).HasColumnName("iAutarquiaId");
        builder.Property(x => x.CriterioId).HasColumnName("iCriterioId");
        builder.Property(x => x.Responsavel).HasColumnName("sResponsavel").IsRequired().HasMaxLength(150);
        // A tabela existente não possui colunas de auditoria.
        builder.Ignore(x => x.DataCadastro);
        builder.Ignore(x => x.DataAtualizacao);
        builder.HasOne(x => x.Autarquia).WithMany(x => x.Associacoes).HasForeignKey(x => x.AutarquiaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Criterio).WithMany(x => x.Associacoes).HasForeignKey(x => x.CriterioId) .OnDelete(DeleteBehavior.Restrict);
    }
}
