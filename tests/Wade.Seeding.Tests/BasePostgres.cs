using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Wade.Modules.Acces;
using Wade.Modules.Pilotage;
using Wade.Modules.Referentiels;
using Wade.Seeder;
using Wade.SharedKernel.Seeding;

namespace Wade.Seeding.Tests;

/// <summary>
/// Test d'intégration sur un vrai PostgreSQL. La variable WADE_TEST_DB donne une connexion
/// d'administration (droit CREATE DATABASE) ; sans elle, le test est ignoré et le dit.
/// </summary>
public sealed class FactPostgresAttribute : FactAttribute
{
    public FactPostgresAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(BasePostgres.Variable)))
        {
            Skip = $"{BasePostgres.Variable} non défini : pas de PostgreSQL pour les tests d'intégration.";
        }
    }
}

/// <summary>Une base neuve par test, migrée, supprimée à la fin.</summary>
public abstract class BasePostgres : IAsyncLifetime
{
    public const string Variable = "WADE_TEST_DB";

    private readonly string nomBase = $"wade_test_{Guid.NewGuid():N}";
    private string? dossierCopie;

    protected string Chaine { get; private set; } = string.Empty;

    /// <summary>Les sources livrées avec l'exécutable (fichiers d'AMELEGAL inclus).</summary>
    protected static string SourcesLivrees => Path.Combine(AppContext.BaseDirectory, "donnees");

    public async Task InitializeAsync()
    {
        var admin = Environment.GetEnvironmentVariable(Variable);
        if (string.IsNullOrEmpty(admin))
        {
            return;
        }

        await using (var c = new NpgsqlConnection(admin))
        {
            await c.OpenAsync();
            await using var cmd = new NpgsqlCommand($"CREATE DATABASE \"{nomBase}\"", c);
            await cmd.ExecuteNonQueryAsync();
        }

        Chaine = new NpgsqlConnectionStringBuilder(admin) { Database = nomBase, Pooling = false }.ConnectionString;
        await Orchestrateur().MigrerAsync(CancellationToken.None);
    }

    public async Task DisposeAsync()
    {
        if (dossierCopie is not null)
        {
            Directory.Delete(dossierCopie, recursive: true);
        }

        var admin = Environment.GetEnvironmentVariable(Variable);
        if (string.IsNullOrEmpty(admin))
        {
            return;
        }

        await using var c = new NpgsqlConnection(admin);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{nomBase}\" WITH (FORCE)", c);
        await cmd.ExecuteNonQueryAsync();
    }

    protected OrchestrateurSeed Orchestrateur(string? sources = null, string environnement = "Development") =>
        new(Chaine, new SourcesSeed(sources ?? SourcesLivrees),
            [.. SeedersReferentiels.Tous(), .. SeedersPilotage.Tous(), .. SeedersAcces.Tous()],
            environnement, TimeProvider.System, NullLogger<OrchestrateurSeed>.Instance);

    protected Task<IReadOnlyList<BilanSeeder>> Executer(OptionsSeed? options = null, string? sources = null, string environnement = "Development") =>
        Orchestrateur(sources, environnement).ExecuterAsync(options ?? new OptionsSeed(), CancellationToken.None);

    /// <summary>Copie modifiable des sources, pour simuler une livraison d'AMELEGAL.</summary>
    protected string CopierSources()
    {
        dossierCopie = Path.Combine(Path.GetTempPath(), $"wade-sources-{Guid.NewGuid():N}");
        foreach (var f in Directory.EnumerateFiles(SourcesLivrees, "*", SearchOption.AllDirectories))
        {
            var cible = Path.Combine(dossierCopie, Path.GetRelativePath(SourcesLivrees, f));
            Directory.CreateDirectory(Path.GetDirectoryName(cible)!);
            File.Copy(f, cible);
        }

        return dossierCopie;
    }

    protected async Task<long> Compter(string sql)
    {
        await using var c = new NpgsqlConnection(Chaine);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        return Convert.ToInt64(await cmd.ExecuteScalarAsync(), System.Globalization.CultureInfo.InvariantCulture);
    }

    protected async Task<string?> Lire(string sql)
    {
        await using var c = new NpgsqlConnection(Chaine);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        return (await cmd.ExecuteScalarAsync())?.ToString();
    }

    protected async Task ExecuterSql(string sql)
    {
        await using var c = new NpgsqlConnection(Chaine);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        await cmd.ExecuteNonQueryAsync();
    }
}
