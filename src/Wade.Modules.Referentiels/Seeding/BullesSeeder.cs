using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Domaine;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Les bulles d'information : socle commun et surcharges par juridiction (bulles-information.json,
/// livrables D01 et D02). La règle d'héritage est appliquée à la lecture, pas au chargement :
/// on stocke le socle et les surcharges séparément, comme dans le fichier.
/// </summary>
public sealed class BullesSeeder : ISeeder
{
    public const string Fichier = SourcesSeed.DossierCommun + "/bulles-information.json";

    public string Nom => "referentiels.bulles";
    public int Ordre => 130;

    public IReadOnlyList<string> Sources(SourcesSeed sources) =>
        [Fichier, .. sources.Juridictions().Select(SourcesSeed.Referentiel)];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        using var doc = contexte.Sources.LireJson(Fichier);
        var racine = doc.RootElement;
        var meta = JsonSource.Objet(racine, "meta", Fichier);
        var juridictions = contexte.Sources.Juridictions();
        var r = new ResultatSeed();

        var jeu = new JeuBulles
        {
            Version = JsonSource.Texte(meta, "version", Fichier),
            Date = meta.TryGetProperty("date", out _) ? JsonSource.Date(meta, "date", Fichier) : null,
            ReserveInterpretation = JsonSource.Texte(meta, "reserve_interpretation", Fichier),
            RegleHeritage = JsonSource.Texte(meta, "regle_heritage", Fichier),
            Empreinte = contexte.Sources.Empreinte(Fichier),
        };

        var ordre = 0;
        var bulles = JsonSource.Tableau(racine, "socle", Fichier).EnumerateArray().Select(b => new Bulle
        {
            Id = JsonSource.Texte(b, "id", Fichier),
            Ordre = ++ordre,
            Domaine = JsonSource.Texte(b, "domaine", Fichier),
            Libelle = JsonSource.Texte(b, "libelle", Fichier),
            Determinante = JsonSource.Booleen(b, "determinante"),
            Champs = JsonSource.Textes(b, "champs"),
            Definition = JsonSource.Texte(b, "definition", Fichier),
            Exemples = JsonSource.Textes(b, "exemples"),
            ContreExemple = JsonSource.TexteOuNull(b, "contre_exemple"),
            Consequence = JsonSource.Texte(b, "consequence", Fichier),
            FicheDeveloppee = JsonSource.Booleen(b, "fiche_developpee"),
        }).ToList();
        var ids = bulles.Select(b => b.Id).ToHashSet();

        var surcharges = new List<SurchargeBulle>();
        foreach (var bloc in JsonSource.Objet(racine, "surcharges", Fichier).EnumerateObject())
        {
            if (!juridictions.Contains(bloc.Name))
            {
                throw new SeedException($"{Fichier} : surcharges pour la juridiction inconnue « {bloc.Name} ».");
            }

            foreach (var s in bloc.Value.EnumerateObject())
            {
                if (s.Name.StartsWith('_'))
                {
                    if (s.Name == "_texte")
                    {
                        ControlerTexte(contexte, bloc.Name, s.Value.GetString(), r);
                    }

                    continue;
                }

                if (!ids.Contains(s.Name))
                {
                    throw new SeedException($"{Fichier} : surcharge {bloc.Name} de la notion « {s.Name} », absente du socle.");
                }

                var aReference = s.Value.TryGetProperty("reference", out var reference);
                surcharges.Add(new SurchargeBulle
                {
                    BulleId = s.Name,
                    JuridictionCode = bloc.Name,
                    ReferenceSurchargee = aReference,
                    Reference = aReference && reference.ValueKind == JsonValueKind.String ? reference.GetString() : null,
                    Definition = JsonSource.TexteOuNull(s.Value, "definition"),
                    Consequence = JsonSource.TexteOuNull(s.Value, "consequence"),
                });
            }
        }

        await using var db = await contexte.OuvrirAsync(ReferentielsDbContext.Creer, annulation);
        await Synchronisation.SynchroniserAsync(db, db.JeuxBulles, [jeu], x => x.Version,
            x => new { x.Date, x.ReserveInterpretation, x.RegleHeritage, x.Empreinte }, r, "Jeu de bulles", annulation);
        await Synchronisation.SynchroniserAsync(db, db.Bulles, bulles, x => x.Id,
            x => new { x.Ordre, x.Domaine, x.Libelle, x.Determinante, x.Champs, x.Definition, x.Exemples, x.ContreExemple, x.Consequence, x.FicheDeveloppee },
            r, "Bulle", annulation);
        await db.SaveChangesAsync(annulation);
        await Synchronisation.SynchroniserAsync(db, db.SurchargesBulles, surcharges, x => (x.BulleId, x.JuridictionCode),
            x => new { x.ReferenceSurchargee, x.Reference, x.Definition, x.Consequence }, r, "Surcharge de bulle", annulation);
        await db.SaveChangesAsync(annulation);

        // Les champs du registre renvoient à leur bulle par aide_id : on signale les renvois sans bulle.
        var aides = await db.DefinitionsChamps.Where(c => c.AideId != null).Select(c => new { c.Id, c.AideId }).ToListAsync(annulation);
        foreach (var a in aides.Where(a => !ids.Contains(a.AideId!)))
        {
            r.Avertir($"Champ {a.Id} : sa bulle « {a.AideId} » n'existe pas dans {Fichier}.");
        }

        return r;
    }

    private static void ControlerTexte(ContexteSeed contexte, string juridiction, string? texte, ResultatSeed r)
    {
        var fichier = SourcesSeed.Referentiel(juridiction);
        using var referentiel = contexte.Sources.LireJson(fichier);
        var intitule = referentiel.RootElement.TryGetProperty("sources", out var s)
            && s.TryGetProperty("texte_principal", out var t) ? JsonSource.TexteOuNull(t, "intitule") : null;
        if (intitule is not null && texte is not null && !intitule.StartsWith(texte, StringComparison.Ordinal) && !texte.StartsWith(intitule, StringComparison.Ordinal))
        {
            r.Avertir($"{juridiction} : le texte des bulles (« {texte} ») diffère du texte principal du référentiel (« {intitule} »).");
        }
    }
}
