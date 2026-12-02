using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Wade.Infrastructure.Persistance;

namespace Wade.Seeder;

/// <summary>Une exécution réussie d'un seeder : quelles sources, avec quel résultat.</summary>
public sealed class ExecutionSeed
{
    public long Id { get; init; }
    public required string Seeder { get; init; }
    public int Revision { get; init; }
    public required string EmpreinteSources { get; init; }
    public DateTimeOffset ExecuteLe { get; init; }
    public required string Bilan { get; init; }
    public int Avertissements { get; init; }
}

/// <summary>Historique des seeders, dans le schéma <c>seed</c>.</summary>
public sealed class HistoriqueSeedDbContext(DbContextOptions<HistoriqueSeedDbContext> options) : DbContext(options)
{
    public const string Schema = "seed";

    public DbSet<ExecutionSeed> Executions => Set<ExecutionSeed>();

    public static HistoriqueSeedDbContext Creer(string chaineConnexion) =>
        new(ConfigurationBase.Options<HistoriqueSeedDbContext>(chaineConnexion, Schema));

    public static HistoriqueSeedDbContext Creer(System.Data.Common.DbConnection connexion) =>
        new(ConfigurationBase.Options<HistoriqueSeedDbContext>(connexion, Schema));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<ExecutionSeed>(e =>
        {
            e.ToTable("execution");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).UseIdentityAlwaysColumn();
            e.Property(x => x.EmpreinteSources).HasMaxLength(64).IsFixedLength();
            e.HasIndex(x => new { x.Seeder, x.ExecuteLe });
        });
    }
}

/// <summary>Fabrique utilisée par <c>dotnet ef</c> pour générer les migrations.</summary>
public sealed class HistoriqueSeedDbContextConception : IDesignTimeDbContextFactory<HistoriqueSeedDbContext>
{
    public HistoriqueSeedDbContext CreateDbContext(string[] args) => HistoriqueSeedDbContext.Creer(ConfigurationBase.ChaineConception());
}
