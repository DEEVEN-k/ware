using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Domaine;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Les 70 champs de la fiche de registre et leur caractère obligatoire par juridiction
/// (registre-champs.csv, livrable C12).
/// </summary>
public sealed class DefinitionsChampsSeeder : ISeeder
{
    public const string Fichier = SourcesSeed.DossierCommun + "/registre-champs.csv";

    private static readonly Dictionary<string, TypeChamp> Types = new()
    {
        ["texte"] = TypeChamp.Texte,
        ["texte long"] = TypeChamp.TexteLong,
        ["booleen"] = TypeChamp.Booleen,
        ["date"] = TypeChamp.Date,
        ["liste"] = TypeChamp.Liste,
        ["liste multiple"] = TypeChamp.ListeMultiple,
        ["tranche"] = TypeChamp.Tranche,
        ["tableau"] = TypeChamp.Tableau,
        ["fichier"] = TypeChamp.Fichier,
        ["fichiers"] = TypeChamp.Fichiers,
        ["courriel"] = TypeChamp.Courriel,
        ["telephone"] = TypeChamp.Telephone,
    };

    private static readonly Dictionary<string, Exigence> Exigences = new()
    {
        ["O"] = Exigence.Obligatoire,
        ["R"] = Exigence.Recommande,
        ["C"] = Exigence.Conditionnel,
    };

    public string Nom => "referentiels.champs";
    public int Ordre => 120;

    public IReadOnlyList<string> Sources(SourcesSeed sources) => [Fichier];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        var juridictions = contexte.Sources.Juridictions();
        var colonnesExigence = juridictions.Select(j => $"obligatoire_{j}").ToArray();
        var lignes = Csv.Lire(contexte.Sources, Fichier,
            ["id", "niveau", "juridiction", "bloc", "libelle_affiche", "type", "valeurs", "alimente_moteur",
             "rubrique_socle_commun", "aide_id", "export_registre", "note", .. colonnesExigence]);

        var champs = new List<DefinitionChamp>();
        var exigences = new List<ExigenceChamp>();
        var ordre = 0;
        foreach (var l in lignes)
        {
            var id = Requis(l, "id");
            var portee = Requis(l, "juridiction");
            if (portee != "commun" && !juridictions.Contains(portee))
            {
                throw new SeedException($"{Fichier} : {id} est rattaché à la juridiction inconnue « {portee} ».");
            }

            var (valeurs, sourceValeurs) = AnalyseValeurs.Analyser(l["valeurs"]);
            champs.Add(new DefinitionChamp
            {
                Id = id,
                Ordre = ++ordre,
                Niveau = Requis(l, "niveau") switch
                {
                    "organisation" => NiveauChamp.Organisation,
                    "traitement" => NiveauChamp.Traitement,
                    var n => throw new SeedException($"{Fichier} : {id} a un niveau inconnu « {n} »."),
                },
                Juridiction = portee,
                Bloc = Requis(l, "bloc"),
                LibelleAffiche = Requis(l, "libelle_affiche"),
                Type = Types.TryGetValue(Requis(l, "type"), out var t)
                    ? t
                    : throw new SeedException($"{Fichier} : {id} a un type inconnu « {l["type"]} »."),
                Valeurs = valeurs,
                SourceValeurs = sourceValeurs,
                AlimenteMoteur = OuiNon(l, "alimente_moteur", id),
                RubriqueSocle = Vide(l["rubrique_socle_commun"]),
                AideId = Vide(l["aide_id"]),
                ExportRegistre = OuiNon(l, "export_registre", id),
                Note = Vide(l["note"]),
            });

            foreach (var j in juridictions)
            {
                var valeur = l[$"obligatoire_{j}"];
                if (valeur.Length == 0)
                {
                    continue; // Champ non servi dans cette juridiction.
                }

                exigences.Add(new ExigenceChamp
                {
                    ChampId = id,
                    JuridictionCode = j,
                    Niveau = Exigences.TryGetValue(valeur, out var e)
                        ? e
                        : throw new SeedException($"{Fichier} : {id}, obligatoire_{j} vaut « {valeur} » (O, R ou C attendu)."),
                });
            }
        }

        await using var db = await contexte.OuvrirAsync(ReferentielsDbContext.Creer, annulation);
        var r = new ResultatSeed();
        await Synchronisation.SynchroniserAsync(db, db.DefinitionsChamps, champs, x => x.Id,
            x => new { x.Ordre, x.Niveau, x.Juridiction, x.Bloc, x.LibelleAffiche, x.Type, x.Valeurs, x.SourceValeurs, x.AlimenteMoteur, x.RubriqueSocle, x.AideId, x.ExportRegistre, x.Note },
            r, "Champ", annulation);
        await db.SaveChangesAsync(annulation);
        await Synchronisation.SynchroniserAsync(db, db.ExigencesChamps, exigences, x => (x.ChampId, x.JuridictionCode),
            x => new { x.Niveau }, r, "Exigence", annulation);
        await db.SaveChangesAsync(annulation);
        return r;
    }

    private static string Requis(Dictionary<string, string> l, string colonne) =>
        l[colonne] is { Length: > 0 } v ? v : throw new SeedException($"{Fichier} : « {colonne} » vide pour {l["id"]}.");

    private static string? Vide(string v) => v.Length == 0 ? null : v;

    private static bool OuiNon(Dictionary<string, string> l, string colonne, string id) => l[colonne] switch
    {
        "oui" => true,
        "non" or "" => false,
        var v => throw new SeedException($"{Fichier} : {id}, {colonne} vaut « {v} » (oui, non ou vide attendu)."),
    };
}
