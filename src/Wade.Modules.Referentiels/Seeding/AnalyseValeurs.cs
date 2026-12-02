namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Interprète la colonne « valeurs » du CSV, qui mêle trois formes :
/// une énumération (« interne, externe »), une énumération précédée de son origine
/// (« par classification : données simples, données sensibles ») et une simple origine
/// (« nomenclature Waɖɛ », « juridictions publiées »), dont les valeurs viennent d'ailleurs.
/// </summary>
public static class AnalyseValeurs
{
    public static (List<string> Valeurs, string? Source) Analyser(string brut)
    {
        var texte = brut.Trim();
        if (texte.Length == 0)
        {
            return ([], null);
        }

        string? source = null;
        var deuxPoints = texte.IndexOf(" : ", StringComparison.Ordinal);
        if (deuxPoints > 0)
        {
            source = texte[..deuxPoints].Trim();
            texte = texte[(deuxPoints + 3)..];
        }

        if (!texte.Contains(',', StringComparison.Ordinal))
        {
            return source is null ? ([], texte) : ([texte], source);
        }

        // Une virgule suivie d'un espace sépare les valeurs ; « 1 000 à 9 999 » reste entier.
        var valeurs = texte.Split(", ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
        return (valeurs, source);
    }
}
