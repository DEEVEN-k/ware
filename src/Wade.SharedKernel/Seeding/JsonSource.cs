using System.Text.Json;
namespace Wade.SharedKernel.Seeding;

/// <summary>Lecture stricte du JSON d'AMELEGAL : une propriété attendue absente est une erreur de source.</summary>
public static class JsonSource
{
    public static JsonElement Objet(JsonElement e, string nom, string fichier) =>
        e.TryGetProperty(nom, out var v) && v.ValueKind == JsonValueKind.Object
            ? v
            : throw new SeedException($"{fichier} : objet « {nom} » attendu.");

    public static JsonElement Tableau(JsonElement e, string nom, string fichier) =>
        e.TryGetProperty(nom, out var v) && v.ValueKind == JsonValueKind.Array
            ? v
            : throw new SeedException($"{fichier} : tableau « {nom} » attendu.");

    public static string Texte(JsonElement e, string nom, string fichier) =>
        TexteOuNull(e, nom) is { Length: > 0 } t
            ? t
            : throw new SeedException($"{fichier} : texte « {nom} » attendu.");

    public static string? TexteOuNull(JsonElement e, string nom) =>
        e.TryGetProperty(nom, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public static bool Booleen(JsonElement e, string nom, bool defaut = false) =>
        e.TryGetProperty(nom, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : defaut;

    public static List<string> Textes(JsonElement e, string nom) =>
        e.TryGetProperty(nom, out var v) && v.ValueKind == JsonValueKind.Array
            ? [.. v.EnumerateArray().Select(x => x.GetString() ?? string.Empty)]
            : [];

    public static DateOnly Date(JsonElement e, string nom, string fichier) =>
        DateOnly.TryParseExact(Texte(e, nom, fichier), "yyyy-MM-dd", out var d)
            ? d
            : throw new SeedException($"{fichier} : date « {nom} » au format AAAA-MM-JJ attendue.");
}
