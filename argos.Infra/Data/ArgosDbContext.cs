using argos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace argos.Infra.Data;

public class ArgosDbContext : DbContext
{
    public ArgosDbContext(DbContextOptions<ArgosDbContext> options) : base(options) { }

    public DbSet<Autarquia> Autarquias                 => Set<Autarquia>();
    public DbSet<Criterio> Criterios                   => Set<Criterio>();
    public DbSet<Usuario> Usuarios                     => Set<Usuario>();
    public DbSet<AutarquiaCriterio> AutarquiaCriterios => Set<AutarquiaCriterio>();
    public DbSet<Controle> Controles                   => Set<Controle>();

    /// <summary>
    /// Aplica automaticamente todas as classes IEntityTypeConfiguration
    /// localizadas neste assembly.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArgosDbContext).Assembly);
    }
}
