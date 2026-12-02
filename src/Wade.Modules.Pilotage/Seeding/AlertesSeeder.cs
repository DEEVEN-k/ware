using System.Globalization;
using System.Text.Json;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Pilotage.Domaine;
using Wade.Modules.Pilotage.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Pilotage.Seeding;

/// <summary>Les 13 types d'alerte AL-01 à AL-13 (livrable G02, alertes.json).</summary>
public sealed class AlertesSeeder : ISeeder
{
    public const string Fichier = SourcesSeed.DossierCommun + "/alertes.json";

    public string Nom => "pilotage.alertes";
    public int Ordre => 200;

    public IReadOnlyList<string> Sources(SourcesSeed sources) => [Fichier];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        using var doc = contexte.Sources.LireJson(Fichier);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new SeedException($"{Fichier} : un tableau d'alertes est attendu.");
        }

        var alertes = doc.RootElement.EnumerateArray().Select(Lire).ToList();

        await using var db = await contexte.OuvrirAsync(PilotageDbContext.Creer, annulation);
        var r = new ResultatSeed();
        await Synchronisation.SynchroniserAsync(db, db.DefinitionsAlertes, alertes, x => x.Code,
            x => new { x.Objet, x.FaitGenerateur, x.Declenchement, x.Rappel, x.Canal, x.Urgence, x.ModeleLibelle, x.ParametrableOrganisation, x.ObjetParametrage },
            r, "Alerte", annulation);
        await db.SaveChangesAsync(annulation);
        return r;
    }

    private static DefinitionAlerte Lire(JsonElement a)
    {
        var code = JsonSource.Texte(a, "code", Fichier);
        var urgence = JsonSource.Texte(a, "urgence", Fichier);

        // « oui, délai » : paramétrable, et l'objet du paramétrage suit la virgule.
        var parametrable = JsonSource.Texte(a, "parametrable_organisation", Fichier);
        var morceaux = parametrable.Split(',', 2, StringSplitOptions.TrimEntries);

        return new DefinitionAlerte
        {
            Code = code,
            Objet = JsonSource.Texte(a, "objet", Fichier),
            FaitGenerateur = JsonSource.Texte(a, "fait_generateur", Fichier),
            Declenchement = JsonSource.Texte(a, "declenchement", Fichier),
            Rappel = JsonSource.Texte(a, "rappel", Fichier),
            Canal = JsonSource.Texte(a, "canal", Fichier) switch
            {
                "application" => CanalAlerte.Application,
                "application et courriel" => CanalAlerte.ApplicationEtCourriel,
                var c => throw new SeedException($"{Fichier} : {code} a un canal inconnu « {c} »."),
            },
            Urgence = int.TryParse(urgence, NumberStyles.None, CultureInfo.InvariantCulture, out var u) && u >= 1
                ? u
                : throw new SeedException($"{Fichier} : {code} a une urgence invalide « {urgence} »."),
            ModeleLibelle = JsonSource.Texte(a, "libelle", Fichier),
            ParametrableOrganisation = morceaux[0] switch
            {
                "oui" => true,
                "non" => false,
                _ => throw new SeedException($"{Fichier} : {code}, parametrable_organisation vaut « {parametrable} »."),
            },
            ObjetParametrage = morceaux.Length > 1 ? morceaux[1] : null,
        };
    }
}
