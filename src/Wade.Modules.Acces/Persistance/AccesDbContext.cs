using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Acces.Domaine;

namespace Wade.Modules.Acces.Persistance;

/// <summary>Tables du module Accès, dans le schéma <c>acces</c>.</summary>
public sealed class AccesDbContext(DbContextOptions<AccesDbContext> options) : DbContext(options)
{
    public const string Schema = "acces";

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<ServiceDirection> Services => Set<ServiceDirection>();
    public DbSet<MembreOrganisation> MembresOrganisation => Set<MembreOrganisation>();
    public DbSet<Cabinet> Cabinets => Set<Cabinet>();
    public DbSet<MembreCabinet> MembresCabinet => Set<MembreCabinet>();
    public DbSet<Mandat> Mandats => Set<Mandat>();
    public DbSet<AffectationConsultant> Affectations => Set<AffectationConsultant>();

    public static AccesDbContext Creer(string chaineConnexion) =>
        new(ConfigurationBase.Options<AccesDbContext>(chaineConnexion, Schema));

    public static AccesDbContext Creer(DbConnection connexion) =>
        new(ConfigurationBase.Options<AccesDbContext>(connexion, Schema));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Utilisateur>(e =>
        {
            e.ToTable("utilisateur");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Courriel).IsUnique();
        });

        modelBuilder.Entity<Organisation>(e =>
        {
            e.ToTable("organisation");
            e.HasKey(x => x.Id);
            e.Property(x => x.PaysEtablissement).HasMaxLength(8);
            e.HasOne<Organisation>().WithMany().HasForeignKey(x => x.GroupeParentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceDirection>(e =>
        {
            e.ToTable("service");
            e.HasKey(x => x.Id);
            e.HasOne<Organisation>().WithMany().HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ServiceDirection>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        });

        // Un compte est rattaché à une seule organisation ou à un seul cabinet (G04) : la clé est l'utilisateur.
        modelBuilder.Entity<MembreOrganisation>(e =>
        {
            e.ToTable("membre_organisation");
            e.HasKey(x => x.UtilisateurId);
            e.PrimitiveCollection(x => x.Roles).ElementType().HasConversion<string>();
            e.HasOne<Utilisateur>().WithOne().HasForeignKey<MembreOrganisation>(x => x.UtilisateurId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Organisation>().WithMany().HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cabinet>(e =>
        {
            e.ToTable("cabinet");
            e.HasKey(x => x.Id);
            e.HasOne<Organisation>().WithOne().HasForeignKey<Cabinet>(x => x.OrganisationPropreId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MembreCabinet>(e =>
        {
            e.ToTable("membre_cabinet");
            e.HasKey(x => x.UtilisateurId);
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
            e.HasOne<Utilisateur>().WithOne().HasForeignKey<MembreCabinet>(x => x.UtilisateurId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Cabinet>().WithMany().HasForeignKey(x => x.CabinetId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Mandat>(e =>
        {
            e.ToTable("mandat");
            e.HasKey(x => x.Id);
            e.Property(x => x.Niveau).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Portee).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Statut).HasConversion<string>().HasMaxLength(20);
            e.PrimitiveCollection(x => x.ActionsReservees).ElementType().HasConversion<string>();
            e.HasOne<Organisation>().WithMany().HasForeignKey(x => x.OrganisationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Cabinet>().WithMany().HasForeignKey(x => x.CabinetId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AffectationConsultant>(e =>
        {
            e.ToTable("affectation");
            e.HasKey(x => new { x.MandatId, x.UtilisateurId });
            e.HasOne<Mandat>().WithMany().HasForeignKey(x => x.MandatId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<MembreCabinet>().WithMany().HasForeignKey(x => x.UtilisateurId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

/// <summary>Fabrique utilisée par <c>dotnet ef</c> pour générer les migrations.</summary>
public sealed class AccesDbContextConception : IDesignTimeDbContextFactory<AccesDbContext>
{
    public AccesDbContext CreateDbContext(string[] args) => AccesDbContext.Creer(ConfigurationBase.ChaineConception());
}
