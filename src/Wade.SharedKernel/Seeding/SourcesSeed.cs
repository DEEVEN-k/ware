using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Wade.SharedKernel.Seeding;

/// <summary>
/// Accès en lecture aux fichiers sources des seeders. La racine contient :
/// <c>amelegal/commun/</c> (CSV des champs, alertes, bulles), <c>amelegal/{code juridiction}/</c>
/// (référentiel et cas de recette de chaque pays), <c>wade/</c> (transcriptions de livrables Word)
/// et <c>demo/</c>. Ouvrir une juridiction revient à ajouter son dossier : aucun code à modifier.
/// </summary>
public sealed class SourcesSeed
{
    public const string DossierCommun = "amelegal/commun";
    private static readonly JsonDocumentOptions OptionsJson = new() { CommentHandling = JsonCommentHandling.Skip };

    public SourcesSeed(string racine)
    {
        Racine = Path.GetFullPath(racine);
        if (!Directory.Exists(Racine))
        {
            throw new SeedException($"Dossier des sources introuvable : {Racine}");
        }
    }

    public string Racine { get; }

    /// <summary>Codes des juridictions présentes (sous-dossiers de <c>amelegal/</c> autres que <c>commun</c>), triés.</summary>
    public IReadOnlyList<string> Juridictions() =>
        [.. Directory.GetDirectories(Path.Combine(Racine, "amelegal"))
            .Select(Path.GetFileName)
            .OfType<string>()
            .Where(d => d != "commun")
            .Order(StringComparer.Ordinal)];

    public static string Referentiel(string juridiction) => $"amelegal/{juridiction}/referentiel.json";

    public static string CasRecette(string juridiction) => $"amelegal/{juridiction}/cas-de-recette.csv";

    public string Chemin(string relatif)
    {
        var chemin = Path.GetFullPath(Path.Combine(Racine, relatif));
        if (!chemin.StartsWith(Racine, StringComparison.Ordinal))
        {
            throw new SeedException($"Chemin hors du dossier des sources : {relatif}");
        }

        if (!File.Exists(chemin))
        {
            throw new SeedException($"Fichier source introuvable : {relatif}");
        }

        return chemin;
    }

    public byte[] LireOctets(string relatif) => File.ReadAllBytes(Chemin(relatif));

    /// <summary>Texte UTF-8, sans l'éventuelle marque d'ordre (BOM) présente dans les fichiers d'AMELEGAL.</summary>
    public string LireTexte(string relatif)
    {
        var texte = new UTF8Encoding(false, true).GetString(LireOctets(relatif));
        return texte.TrimStart('﻿');
    }

    public JsonDocument LireJson(string relatif)
    {
        try
        {
            return JsonDocument.Parse(LireTexte(relatif), OptionsJson);
        }
        catch (JsonException ex)
        {
            throw new SeedException($"JSON invalide dans {relatif} : {ex.Message}", ex);
        }
    }

    /// <summary>Empreinte SHA-256 d'un fichier, en hexadécimal minuscule.</summary>
    public string Empreinte(string relatif) => Convert.ToHexStringLower(SHA256.HashData(LireOctets(relatif)));

    /// <summary>Empreinte combinée d'un ensemble de fichiers (nom et contenu de chacun).</summary>
    public string Empreinte(IEnumerable<string> relatifs)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var r in relatifs.Order(StringComparer.Ordinal))
        {
            sha.AppendData(Encoding.UTF8.GetBytes(r + "\n"));
            sha.AppendData(LireOctets(r));
        }

        return Convert.ToHexStringLower(sha.GetHashAndReset());
    }
}
