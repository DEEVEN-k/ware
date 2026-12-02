using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Wade.Infrastructure.Persistance;

/// <summary>
/// Forme canonique d'une valeur JSON : clés triées, sans espaces, nombres normalisés.
/// PostgreSQL réécrit le jsonb (ordre des clés, espaces) : on compare donc des formes canoniques.
/// </summary>
public static class JsonCanonique
{
    public static string Texte(JsonElement e)
    {
        var sb = new StringBuilder();
        Ecrire(e, sb);
        return sb.ToString();
    }

    public static string Texte(JsonDocument d) => Texte(d.RootElement);

    private static void Ecrire(JsonElement e, StringBuilder sb)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.Object:
                sb.Append('{');
                var premier = true;
                foreach (var p in e.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    sb.Append(premier ? string.Empty : ",").Append(JsonSerializer.Serialize(p.Name)).Append(':');
                    Ecrire(p.Value, sb);
                    premier = false;
                }

                sb.Append('}');
                break;
            case JsonValueKind.Array:
                sb.Append('[').AppendJoin(',', e.EnumerateArray().Select(Texte)).Append(']');
                break;
            case JsonValueKind.Number:
                // « G29 » retire les zéros de fin que le type decimal conserve (5.0 → 5).
                sb.Append(e.GetDecimal().ToString("G29", CultureInfo.InvariantCulture));
                break;
            default:
                sb.Append(e.GetRawText());
                break;
        }
    }
}
