using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>Lecture des CSV d'AMELEGAL : séparateur « ; », UTF-8 avec BOM, champs entre guillemets autorisés.</summary>
internal static class Csv
{
    public static List<Dictionary<string, string>> Lire(SourcesSeed sources, string fichier, params string[] colonnesRequises)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            TrimOptions = TrimOptions.Trim,
            DetectColumnCountChanges = true,
        };
        using var lecteur = new StringReader(sources.LireTexte(fichier));
        using var csv = new CsvReader(lecteur, config);
        csv.Read();
        csv.ReadHeader();
        var entetes = csv.HeaderRecord ?? throw new SeedException($"{fichier} : ligne d'en-tête absente.");
        var manquantes = colonnesRequises.Except(entetes).ToList();
        if (manquantes.Count > 0)
        {
            throw new SeedException($"{fichier} : colonnes manquantes : {string.Join(", ", manquantes)}.");
        }

        var lignes = new List<Dictionary<string, string>>();
        try
        {
            while (csv.Read())
            {
                lignes.Add(entetes.ToDictionary(h => h, h => csv.GetField(h) ?? string.Empty));
            }
        }
        catch (CsvHelperException ex)
        {
            throw new SeedException($"{fichier} : ligne {csv.Parser.Row} illisible : {ex.Message}", ex);
        }

        return lignes;
    }
}
