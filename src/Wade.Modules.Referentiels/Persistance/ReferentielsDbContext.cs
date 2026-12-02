using System.Data.Common;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Design;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Domaine;

namespace Wade.Modules.Referentiels.Persistance;

/// <summary>Tables du module Référentiels, dans le schéma <c>referentiel</c>.</summary>
public sealed class ReferentielsDbContext(DbContextOptions<ReferentielsDbContext> options) : DbContext(options)
{
    public const string Schema = "referentiel";

    public DbSet<Juridiction> Juridictions => Set<Juridiction>();
    public DbSet<ReferentielVersion> Versions => Set<ReferentielVersion>();
    public DbSet<DefinitionChamp> DefinitionsChamps => Set<DefinitionChamp>();
    public DbSet<ExigenceChamp> ExigencesChamps => Set<ExigenceChamp>();
    public DbSet<JeuBulles> JeuxBulles => Set<JeuBulles>();
    public DbSet<Bulle> Bulles => Set<Bulle>();
    public DbSet<SurchargeBulle> SurchargesBulles => Set<SurchargeBulle>();
    public DbSet<CasRecette> CasRecette => Set<CasRecette>();

    public static ReferentielsDbContext Creer(string chaineConnexion) =>
        new(ConfigurationBase.Options<ReferentielsDbContext>(chaineConnexion, Schema));

    public static ReferentielsDbContext Creer(DbConnection connexion) =>
        new(ConfigurationBase.Options<ReferentielsDbContext>(connexion, Schema));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Juridiction>(e =>
        {
            e.ToTable("juridiction");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(8);
        });

        modelBuilder.Entity<ReferentielVersion>(e =>
        {
            e.ToTable("version");
            e.HasKey(x => x.Id);
            e.Property(x => x.Statut).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Contenu).HasColumnType("jsonb");
            e.Property(x => x.Empreinte).HasMaxLength(64).IsFixedLength();
            e.HasIndex(x => new { x.JuridictionCode, x.Numero }).IsUnique();

            // Une seule version publiée par juridiction à un instant donné (07, § 7.2).
            e.HasIndex(x => x.JuridictionCode).IsUnique()
                .HasFilter($"statut = '{nameof(StatutReferentiel.Publie)}'")
                .HasDatabaseName("ux_version_une_publiee_par_juridiction");
            e.HasOne<Juridiction>().WithMany().HasForeignKey(x => x.JuridictionCode).OnDelete(DeleteBehavior.Restrict);
            e.Ignore(x => x.EstFigee);
        });

        modelBuilder.Entity<DefinitionChamp>(e =>
        {
            e.ToTable("definition_champ");
            e.HasKey(x => x.Id);
            e.Property(x => x.Niveau).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.Ordre);
        });

        modelBuilder.Entity<ExigenceChamp>(e =>
        {
            e.ToTable("exigence_champ");
            e.HasKey(x => new { x.ChampId, x.JuridictionCode });
            e.Property(x => x.Niveau).HasConversion<string>().HasMaxLength(20);
            e.HasOne<DefinitionChamp>().WithMany().HasForeignKey(x => x.ChampId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Juridiction>().WithMany().HasForeignKey(x => x.JuridictionCode).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JeuBulles>(e =>
        {
            e.ToTable("jeu_bulles");
            e.HasKey(x => x.Version);
            e.Property(x => x.Empreinte).HasMaxLength(64).IsFixedLength();
        });

        modelBuilder.Entity<Bulle>(e =>
        {
            e.ToTable("bulle");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Ordre);
        });

        modelBuilder.Entity<SurchargeBulle>(e =>
        {
            e.ToTable("surcharge_bulle");
            e.HasKey(x => new { x.BulleId, x.JuridictionCode });
            e.HasOne<Bulle>().WithMany().HasForeignKey(x => x.BulleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Juridiction>().WithMany().HasForeignKey(x => x.JuridictionCode).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CasRecette>(e =>
        {
            e.ToTable("cas_recette");
            e.HasKey(x => x.Code);
            e.Property(x => x.Reponses).HasColumnType("jsonb").HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new(),
                new ValueComparer<Dictionary<string, string>>(
                    (a, b) => a!.Count == b!.Count && !a.Except(b).Any(),
                    v => v.Aggregate(0, (h, kv) => HashCode.Combine(h, kv.Key, kv.Value)),
                    v => new Dictionary<string, string>(v)));
            e.HasOne<Juridiction>().WithMany().HasForeignKey(x => x.JuridictionCode).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

/// <summary>Fabrique utilisée par <c>dotnet ef</c> pour générer les migrations.</summary>
public sealed class ReferentielsDbContextConception : IDesignTimeDbContextFactory<ReferentielsDbContext>
{
    public ReferentielsDbContext CreateDbContext(string[] args) => ReferentielsDbContext.Creer(ConfigurationBase.ChaineConception());
}
