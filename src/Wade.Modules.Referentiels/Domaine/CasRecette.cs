namespace Wade.Modules.Referentiels.Domaine;

/// <summary>Un cas de recette du moteur (I01, cas-de-recette-XX.csv) : réponses données et résultat attendu.</summary>
public sealed class CasRecette
{
    public required string Code { get; init; }
    public required string JuridictionCode { get; set; }
    public int Ordre { get; set; }

    /// <summary>Réponses par question, par exemple TG-Q1 → oui.</summary>
    public Dictionary<string, string> Reponses { get; set; } = [];
    public required string RegimeAttendu { get; set; }
    public required string LibelleAttendu { get; set; }
    public required string Fondement { get; set; }
    public required string MotifAttendu { get; set; }
    public required string AipdAttendue { get; set; }
}
