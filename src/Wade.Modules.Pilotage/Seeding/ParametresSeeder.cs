using System.Text.Json;
using System.Text.RegularExpressions;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Pilotage.Domaine;
using Wade.Modules.Pilotage.Persistance;
using Wade.SharedKernel;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Pilotage.Seeding;

/// <summary>
/// Les valeurs par défaut des paramètres (G07), lues dans <c>wade/parametres-g07.json</c>,
/// transcription du tableau du livrable Word.
/// </summary>
/// <remarks>
/// Une valeur déjà changée par un administrateur n'est jamais écrasée. Les valeurs que G07 dit
/// « reportées dans le référentiel machine » sont comparées au référentiel de chaque juridiction :
/// en cas d'écart, la valeur du référentiel fait foi et l'écart est signalé.
/// </remarks>
public sealed partial class ParametresSeeder : ISeeder
{
    public const string Fichier = "wade/parametres-g07.json";

    public string Nom => "pilotage.parametres";
    public int Ordre => 210;

    public IReadOnlyList<string> Sources(SourcesSeed sources) =>
        [Fichier, .. sources.Juridictions().Select(SourcesSeed.Referentiel)];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        using var doc = contexte.Sources.LireJson(Fichier);
        var source = JsonSource.Texte(JsonSource.Objet(doc.RootElement, "meta", Fichier), "source", Fichier);
        var juridictions = contexte.Sources.Juridictions();
        var r = new ResultatSeed();
        var attendus = new List<Parametre>();

        foreach (var p in JsonSource.Tableau(doc.RootElement, "parametres", Fichier).EnumerateArray())
        {
            var cle = JsonSource.Texte(p, "cle", Fichier);
            var niveau = Enum<PorteeParametre>(p, "niveau", cle);
            var valeur = p.TryGetProperty("valeur", out var v) ? v : throw new SeedException($"{Fichier} : {cle} sans valeur.");
            VerifierDurees(cle, valeur);

            Parametre Nouveau(PorteeParametre portee, string cible, JsonElement valeurRetenue) => new()
            {
                Cle = cle,
                Portee = portee,
                Cible = cible,
                Libelle = JsonSource.Texte(p, "libelle", Fichier),
                Valeur = JsonDocument.Parse(valeurRetenue.GetRawText()),
                NiveauAdministration = niveau,
                ModifiablePar = Enum<AdministrateurParametre>(p, "modifiable_par", cle),
                Source = source,
                ModifieParId = Systeme.SeedId,
                ModifieLe = contexte.Maintenant,
            };

            if (niveau == PorteeParametre.Juridiction)
            {
                var controle = JsonSource.TexteOuNull(p, "controle_referentiel");
                foreach (var j in juridictions)
                {
                    var retenue = controle is null ? valeur : Controler(contexte, j, cle, controle, valeur, r);
                    attendus.Add(Nouveau(PorteeParametre.Juridiction, j, retenue));
                }
            }
            else
            {
                // Niveau Organisation ou Global : la valeur par défaut est globale.
                attendus.Add(Nouveau(PorteeParametre.Global, Parametre.CibleGlobale, valeur));
            }
        }

        await using var db = await contexte.OuvrirAsync(PilotageDbContext.Creer, annulation);
        await Synchronisation.SynchroniserAsync(db, db.Parametres, attendus, x => (x.Cle, x.Portee, x.Cible),
            x => new { x.Libelle, Valeur = JsonCanonique.Texte(x.Valeur), x.NiveauAdministration, x.ModifiablePar, x.Source },
            r, "Paramètre", annulation,
            conserver: x => x.ModifieParId != Systeme.SeedId);
        await db.SaveChangesAsync(annulation);
        return r;
    }

    /// <summary>Compare la valeur de G07 à celle du référentiel de la juridiction ; le référentiel fait foi.</summary>
    private static JsonElement Controler(ContexteSeed contexte, string juridiction, string cle, string controle, JsonElement valeurG07, ResultatSeed r)
    {
        var fichier = SourcesSeed.Referentiel(juridiction);
        using var referentiel = contexte.Sources.LireJson(fichier);
        var racine = referentiel.RootElement;
        JsonElement? trouvee = controle switch
        {
            // Le seuil porté par le critère d'AIPD qui en a un.
            "aipd.seuil" => JsonSource.Tableau(JsonSource.Objet(racine, "aipd", fichier), "criteres", fichier)
                .EnumerateArray().Where(c => c.TryGetProperty("seuil", out _)).Select(c => (JsonElement?)c.GetProperty("seuil").Clone()).FirstOrDefault(),
            // Les proportions du délai auxquelles un rappel part.
            "violations.rappels" => JsonDocument.Parse(JsonSerializer.Serialize(
                JsonSource.Tableau(JsonSource.Objet(racine, "violations", fichier), "rappels", fichier)
                    .EnumerateArray().Select(x => x.GetProperty("proportion_delai").GetDecimal()))).RootElement.Clone(),
            _ => throw new SeedException($"{Fichier} : {cle}, contrôle inconnu « {controle} »."),
        };

        if (trouvee is null)
        {
            r.Avertir($"{juridiction} : {cle} absent du référentiel ({controle}) ; valeur de G07 retenue.");
            return valeurG07;
        }

        if (JsonCanonique.Texte(trouvee.Value) != JsonCanonique.Texte(valeurG07))
        {
            r.Avertir($"{juridiction} : {cle} vaut {trouvee.Value.GetRawText()} dans le référentiel et {valeurG07.GetRawText()} dans G07 ; le référentiel fait foi.");
        }

        return trouvee.Value;
    }


    private static void VerifierDurees(string cle, JsonElement valeur)
    {
        foreach (var t in Textes(valeur))
        {
            if (t.StartsWith('P') && !DureeIso().IsMatch(t))
            {
                throw new SeedException($"{Fichier} : {cle}, « {t} » n'est pas une durée ISO 8601.");
            }
        }
    }

    private static IEnumerable<string> Textes(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => [e.GetString()!],
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Textes),
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Textes(p.Value)),
        _ => [],
    };

    private static T Enum<T>(JsonElement p, string propriete, string cle)
        where T : struct, Enum =>
        System.Enum.TryParse<T>(JsonSource.Texte(p, propriete, Fichier), out var v) && System.Enum.IsDefined(v)
            ? v
            : throw new SeedException($"{Fichier} : {cle}, « {propriete} » invalide ({string.Join(", ", System.Enum.GetNames<T>())} attendu).");

    [GeneratedRegex(@"^P(?!$)(\d+Y)?(\d+M)?(\d+W)?(\d+D)?(T(?=\d)(\d+H)?(\d+M)?(\d+S)?)?$")]
    private static partial Regex DureeIso();
}
