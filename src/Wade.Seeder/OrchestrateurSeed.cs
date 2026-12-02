using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Acces.Persistance;
using Wade.Modules.Pilotage.Persistance;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Seeder;

/// <summary>Bilan d'un seeder dans une exécution.</summary>
public sealed record BilanSeeder(string Seeder, string Etat, ResultatSeed? Resultat, TimeSpan Duree);

/// <summary>
/// Exécute les seeders dans l'ordre, chacun dans sa transaction, et tient l'historique.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Un verrou consultatif PostgreSQL empêche deux exécutions simultanées (plusieurs instances au démarrage).</item>
/// <item>Un seeder dont les sources et la révision n'ont pas changé depuis sa dernière réussite est sauté.</item>
/// <item>Le premier échec arrête tout : les seeders suivants peuvent dépendre de celui-ci.</item>
/// <item>En mode vérification, chaque transaction est annulée : rien n'est écrit, pas même l'historique.</item>
/// </list>
/// </remarks>
public sealed class OrchestrateurSeed(
    string chaineConnexion,
    SourcesSeed sources,
    IEnumerable<ISeeder> seeders,
    string environnement,
    TimeProvider horloge,
    ILogger<OrchestrateurSeed> journal)
{
    /// <summary>Clé du verrou consultatif (pg_advisory_lock) : « WADESEED » en ASCII.</summary>
    private const long CleVerrou = 0x5741444553454544;

    private readonly IReadOnlyList<ISeeder> seeders = Ordonner(seeders);

    public IReadOnlyList<ISeeder> Seeders => seeders;

    /// <summary>Applique les migrations de chaque module, puis celle de l'historique.</summary>
    public async Task MigrerAsync(CancellationToken annulation)
    {
        Func<string, DbContext>[] fabriques =
        [
            AccesDbContext.Creer,
            ReferentielsDbContext.Creer,
            PilotageDbContext.Creer,
            HistoriqueSeedDbContext.Creer,
        ];
        foreach (var creer in fabriques)
        {
            await using var db = creer(chaineConnexion);
            var enAttente = (await db.Database.GetPendingMigrationsAsync(annulation)).ToList();
            await db.Database.MigrateAsync(annulation);
            journal.Migre(db.GetType().Name, enAttente.Count);
        }
    }

    public async Task<IReadOnlyList<BilanSeeder>> ExecuterAsync(OptionsSeed options, CancellationToken annulation)
    {
        var production = string.Equals(environnement, "Production", StringComparison.OrdinalIgnoreCase);
        if (production && options.Demonstration)
        {
            throw new SeedException("Les données de démonstration sont refusées en production.");
        }

        if (production && options.PublierReferentiels)
        {
            throw new SeedException("En production, un référentiel se publie depuis le back-office (acte attribué, C15), pas par le seeder.");
        }

        await using var connexion = new NpgsqlConnection(chaineConnexion);
        await connexion.OpenAsync(annulation);
        await using (var verrou = new NpgsqlCommand("SELECT pg_advisory_lock(@cle)", connexion))
        {
            verrou.Parameters.AddWithValue("cle", CleVerrou);
            await verrou.ExecuteNonQueryAsync(annulation);
        }

        try
        {
            // En vérification, une seule transaction pour tous, annulée à la fin : chaque seeder voit
            // ce que les précédents ont écrit, et rien ne reste. Sinon, une transaction par seeder.
            await using var verification = options.Verification ? await connexion.BeginTransactionAsync(annulation) : null;
            var bilans = new List<BilanSeeder>();
            foreach (var seeder in seeders.Where(s => options.Demonstration || !s.DemonstrationSeulement))
            {
                bilans.Add(await ExecuterUnAsync(seeder, connexion, verification, options, annulation));
            }

            if (verification is not null)
            {
                await verification.RollbackAsync(annulation);
            }

            return bilans;
        }
        finally
        {
            await using var deverrou = new NpgsqlCommand("SELECT pg_advisory_unlock(@cle)", connexion);
            deverrou.Parameters.AddWithValue("cle", CleVerrou);
            await deverrou.ExecuteNonQueryAsync(CancellationToken.None);
        }
    }

    private async Task<BilanSeeder> ExecuterUnAsync(
        ISeeder seeder, NpgsqlConnection connexion, NpgsqlTransaction? verification, OptionsSeed options, CancellationToken annulation)
    {
        var chrono = Stopwatch.StartNew();
        var empreinte = sources.Empreinte(seeder.Sources(sources));

        var propre = verification is null ? await connexion.BeginTransactionAsync(annulation) : null;
        await using var _ = propre;
        var transaction = propre ?? verification!;
        await using var historique = HistoriqueSeedDbContext.Creer(connexion);
        await historique.Database.UseTransactionAsync(transaction, annulation);

        var derniere = await historique.Executions.Where(e => e.Seeder == seeder.Nom)
            .OrderByDescending(e => e.ExecuteLe).FirstOrDefaultAsync(annulation);
        var aJour = derniere is not null && derniere.EmpreinteSources == empreinte && derniere.Revision == seeder.Revision;
        if (aJour && !options.Forcer && !options.Verification && !options.PublierReferentiels)
        {
            journal.Saute(seeder.Nom, derniere!.ExecuteLe);
            return new BilanSeeder(seeder.Nom, "sauté", null, chrono.Elapsed);
        }

        var contexte = new ContexteSeed(connexion, transaction, sources, options, horloge, journal);
        ResultatSeed resultat;
        try
        {
            resultat = await seeder.ExecuterAsync(contexte, annulation);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            journal.Echec(seeder.Nom, ex.Message);
            throw ex is SeedException ? ex : new SeedException($"{seeder.Nom} : {ex.Message}", ex);
        }

        foreach (var avertissement in resultat.Avertissements)
        {
            journal.Avertissement(seeder.Nom, avertissement);
        }

        if (propre is null)
        {
            journal.Verifie(seeder.Nom, resultat.ToString());
            return new BilanSeeder(seeder.Nom, "vérifié", resultat, chrono.Elapsed);
        }

        historique.Executions.Add(new ExecutionSeed
        {
            Seeder = seeder.Nom,
            Revision = seeder.Revision,
            EmpreinteSources = empreinte,
            ExecuteLe = horloge.GetUtcNow(),
            Bilan = JsonSerializer.Serialize(new { resultat.Crees, resultat.Modifies, resultat.Inchanges, resultat.Avertissements }),
            Avertissements = resultat.Avertissements.Count,
        });
        await historique.SaveChangesAsync(annulation);
        await transaction.CommitAsync(annulation);
        journal.Execute(seeder.Nom, resultat.ToString());
        return new BilanSeeder(seeder.Nom, "exécuté", resultat, chrono.Elapsed);
    }

    private static List<ISeeder> Ordonner(IEnumerable<ISeeder> seeders)
    {
        var liste = seeders.OrderBy(s => s.Ordre).ToList();
        var doublon = liste.GroupBy(s => s.Nom).FirstOrDefault(g => g.Count() > 1)
            ?? liste.GroupBy(s => s.Ordre.ToString(System.Globalization.CultureInfo.InvariantCulture)).FirstOrDefault(g => g.Count() > 1);
        if (doublon is not null)
        {
            throw new InvalidOperationException($"Seeders en conflit (nom ou ordre {doublon.Key}) : {string.Join(", ", doublon.Select(s => s.Nom))}.");
        }

        return liste;
    }
}
