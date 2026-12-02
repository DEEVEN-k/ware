using System.Text.Json;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Contrôles d'entrée d'un référentiel : ce que le moteur suppose, vérifié avant le chargement
/// (structure de la Notice § 3). Une erreur bloque ; une incohérence connue est signalée.
/// </summary>
internal static class ControleStructure
{
    public static void Verifier(JsonElement racine, string code, string fichier, ResultatSeed r)
    {
        foreach (var bloc in new[] { "meta", "juridiction", "autorite", "logigramme", "aipd", "violations", "indice" })
        {
            JsonSource.Objet(racine, bloc, fichier);
        }

        var regimes = JsonSource.Tableau(racine, "regimes", fichier).EnumerateArray()
            .Select(x => JsonSource.Texte(x, "id", fichier)).ToList();
        Unicite(regimes, "régime", fichier);

        var logigramme = JsonSource.Objet(racine, "logigramme", fichier);
        var questions = JsonSource.Tableau(logigramme, "questions", fichier).EnumerateArray().ToList();
        var idsQuestions = questions.Select(q => JsonSource.Texte(q, "id", fichier)).ToList();
        Unicite(idsQuestions, "question", fichier);

        var entree = JsonSource.Texte(logigramme, "entree", fichier);
        if (!idsQuestions.Contains(entree))
        {
            throw new SeedException($"{fichier} : la question d'entrée {entree} n'existe pas.");
        }

        // Chaque branche oui/non mène à une question ou à un régime existants.
        var sortiesAtteintes = new HashSet<string>();
        foreach (var q in questions)
        {
            foreach (var branche in new[] { "oui", "non" })
            {
                if (!q.TryGetProperty(branche, out var b))
                {
                    continue;
                }

                var type = JsonSource.Texte(b, "type", fichier);
                var cible = JsonSource.Texte(b, "cible", fichier);
                var connue = type switch
                {
                    "question" => idsQuestions.Contains(cible),
                    "sortie" => regimes.Contains(cible),
                    _ => throw new SeedException($"{fichier} : type de branche inconnu « {type} » ({JsonSource.Texte(q, "id", fichier)}, {branche})."),
                };
                if (!connue)
                {
                    throw new SeedException($"{fichier} : {JsonSource.Texte(q, "id", fichier)} ({branche}) mène à « {cible} », inconnu.");
                }

                if (type == "sortie")
                {
                    sortiesAtteintes.Add(cible);
                }
            }
        }

        foreach (var regime in regimes.Where(x => !sortiesAtteintes.Contains(x)))
        {
            r.Avertir($"{code} : le régime {regime} n'est atteint par aucune branche du logigramme.");
        }

        // Écart 1 du dossier de modélisation : les questions citent des champs « blocN.x » absents du CSV.
        var champsBloc = questions.Select(q => JsonSource.TexteOuNull(q, "champ")).OfType<string>().Count(c => c.StartsWith("bloc", StringComparison.Ordinal));
        if (champsBloc > 0)
        {
            r.Avertir($"{code} : {champsBloc} question(s) citent un champ « blocN.x » au lieu de l'identifiant du CSV (écart 1, à arbitrer par AMELEGAL).");
        }
    }

    private static void Unicite(List<string> ids, string quoi, string fichier)
    {
        var doublon = ids.GroupBy(x => x).FirstOrDefault(g => g.Count() > 1);
        if (doublon is not null)
        {
            throw new SeedException($"{fichier} : identifiant de {quoi} en double : {doublon.Key}.");
        }
    }
}
