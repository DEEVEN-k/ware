using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Pilotage.Domaine;

namespace Wade.Modules.Pilotage.Persistance;

/// <summary>Tables du module Pilotage, dans le schéma <c>pilotage</c>.</summary>
public sealed class PilotageDbContext(DbContextOptions<PilotageDbContext> options) : DbContext(options)
{
    public const string Schema = "pilotage";

    public DbSet<DefinitionAlerte> DefinitionsAlertes => Set<DefinitionAlerte>();
    public DbSet<Parametre> Parametres => Set<Parametre>();

    public static PilotageDbContext Creer(string chaineConnexion) =>
        new(ConfigurationBase.Options<PilotageDbContext>(chaineConnexion, Schema));

    public static PilotageDbContext Creer(DbConnection connexion) =>
        new(ConfigurationBase.Options<PilotageDbContext>(connexion, Schema));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<DefinitionAlerte>(e =>
        {
            e.ToTable("definition_alerte");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(8);
            e.Property(x => x.Canal).HasConversion<string>().HasMaxLength(30);
            e.ToTable(t => t.HasCheckConstraint("ck_definition_alerte_urgence", "urgence >= 1"));
        });

        modelBuilder.Entity<Parametre>(e =>
        {
            e.ToTable("parametre");
            e.HasKey(x => new { x.Cle, x.Portee, x.Cible });
            e.Property(x => x.Portee).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.NiveauAdministration).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.ModifiablePar).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Valeur).HasColumnType("jsonb");
        });
    }
}

/// <summary>Fabrique utilisée par <c>dotnet ef</c> pour générer les migrations.</summary>
public sealed class PilotageDbContextConception : IDesignTimeDbContextFactory<PilotageDbContext>
{
    public PilotageDbContext CreateDbContext(string[] args) => PilotageDbContext.Creer(ConfigurationBase.ChaineConception());
}
