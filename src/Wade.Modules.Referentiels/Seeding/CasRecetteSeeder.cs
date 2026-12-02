using System.Text.RegularExpressions;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Domaine;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Les cas de recette du moteur (livrable I01, cas-de-recette-XX.csv). Ils servent au mode
/// simulation : une version de référentiel n'est publiable que si tous passent (C15).
/// </summary>
public sealed partial class CasRecetteSeeder : ISeeder
{
    public string Nom => "referentiels.cas-recette";
    public int Ordre => 140;

    public IReadOnlyList<string> Sources(SourcesSeed sources) =>
        [.. sources.Juridictions().SelectMany(j => new[] { SourcesSeed.CasRecette(j), SourcesSeed.Referentiel(j) })];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        var r = new ResultatSeed();
        var cas = new List<CasRecette>();
        foreach (var j in contexte.Sources.Juridictions())
        {
            var fichier = SourcesSeed.CasRecette(j);
            var (questions, regimes) = Vocabulaire(contexte, j);
            var lignes = Csv.Lire(contexte.Sources, fichier,
                "cas", "reponses", "regime_attendu", "libelle_attendu", "fondement", "motif_attendu", "aipd_attendue");
            var ordre = 0;
            foreach (var l in lignes)
            {
                var code = l["cas"];
                var reponses = l.Where(kv => QuestionRegex().IsMatch(kv.Key) && kv.Value.Length > 0)
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
                foreach (var q in reponses.Keys.Where(q => !questions.Contains(q)))
                {
                    throw new SeedException($"{fichier} : {code} répond à la question {q}, absente du logigramme de {j}.");
                }

                foreach (var (q, v) in reponses.Where(kv => kv.Value is not ("oui" or "non")))
                {
                    throw new SeedException($"{fichier} : {code}, {q} vaut « {v} » (oui ou non attendu).");
                }

                var regime = l["regime_attendu"];
                if (!regimes.Contains(regime))
                {
                    throw new SeedException($"{fichier} : {code} attend le régime {regime}, absent du référentiel de {j}.");
                }

                // La colonne « reponses » résume les colonnes de questions : elles doivent concorder.
                var resume = string.Join(" / ", reponses.Select(kv => $"{kv.Key}={kv.Value}"));
                if (resume != l["reponses"])
                {
                    r.Avertir($"{fichier} : {code}, le résumé « {l["reponses"]} » ne concorde pas avec les colonnes ({resume}).");
                }

                cas.Add(new CasRecette
                {
                    Code = code,
                    JuridictionCode = j,
                    Ordre = ++ordre,
                    Reponses = reponses,
                    RegimeAttendu = regime,
                    LibelleAttendu = l["libelle_attendu"],
                    Fondement = l["fondement"],
                    MotifAttendu = l["motif_attendu"],
                    AipdAttendue = l["aipd_attendue"],
                });
            }
        }

        await using var db = await contexte.OuvrirAsync(ReferentielsDbContext.Creer, annulation);
        await Synchronisation.SynchroniserAsync(db, db.CasRecette, cas, x => x.Code,
            x => new { x.JuridictionCode, x.Ordre, x.Reponses, x.RegimeAttendu, x.LibelleAttendu, x.Fondement, x.MotifAttendu, x.AipdAttendue },
            r, "Cas de recette", annulation);
        await db.SaveChangesAsync(annulation);
        return r;
    }

    private static (HashSet<string> Questions, HashSet<string> Regimes) Vocabulaire(ContexteSeed contexte, string juridiction)
    {
        var fichier = SourcesSeed.Referentiel(juridiction);
        using var doc = contexte.Sources.LireJson(fichier);
        var questions = JsonSource.Tableau(JsonSource.Objet(doc.RootElement, "logigramme", fichier), "questions", fichier)
            .EnumerateArray().Select(q => JsonSource.Texte(q, "id", fichier)).ToHashSet();
        var regimes = JsonSource.Tableau(doc.RootElement, "regimes", fichier)
            .EnumerateArray().Select(x => JsonSource.Texte(x, "id", fichier)).ToHashSet();
        return (questions, regimes);
    }

    [GeneratedRegex(@"^[A-Z]{2}-Q\d+$")]
    private static partial Regex QuestionRegex();
}
