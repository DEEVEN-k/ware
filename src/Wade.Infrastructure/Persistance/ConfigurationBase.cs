using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace Wade.Infrastructure.Persistance;

/// <summary>Réglages communs aux DbContext des modules : PostgreSQL, noms en snake_case, un schéma par module.</summary>
public static class ConfigurationBase
{
    /// <summary>Options d'un DbContext de module sur une chaîne de connexion.</summary>
    public static DbContextOptions<T> Options<T>(string chaineConnexion, string schema)
        where T : DbContext =>
        Configurer<T>(o => o.UseNpgsql(chaineConnexion, n => n.MigrationsHistoryTable("__ef_migrations", schema)));

    /// <summary>Options d'un DbContext de module sur une connexion déjà ouverte (seeders, transaction partagée).</summary>
    public static DbContextOptions<T> Options<T>(DbConnection connexion, string schema)
        where T : DbContext =>
        Configurer<T>(o => o.UseNpgsql(connexion, n => n.MigrationsHistoryTable("__ef_migrations", schema)));

    private static DbContextOptions<T> Configurer<T>(Action<DbContextOptionsBuilder<T>> fournisseur)
        where T : DbContext
    {
        var b = new DbContextOptionsBuilder<T>();
        fournisseur(b);
        b.UseSnakeCaseNamingConvention();
        return b.Options;
    }

    /// <summary>Chaîne de connexion des outils de conception (dotnet ef), lue dans WADE_DB.</summary>
    public static string ChaineConception() =>
        Environment.GetEnvironmentVariable("WADE_DB")
        ?? "Host=localhost;Database=wade;Username=wade;Password=wade";
}
