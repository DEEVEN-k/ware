namespace Wade.Modules.Pilotage.Domaine;

/// <summary>Canal d'envoi d'une alerte (alertes.json, colonne « canal »).</summary>
public enum CanalAlerte
{
    Application,
    ApplicationEtCourriel,
}

/// <summary>Un des 13 types d'alerte AL-01 à AL-13 (G02, alertes.json).</summary>
public sealed class DefinitionAlerte
{
    public required string Code { get; init; }
    public required string Objet { get; set; }
    public required string FaitGenerateur { get; set; }
    public required string Declenchement { get; set; }
    public required string Rappel { get; set; }
    public CanalAlerte Canal { get; set; }

    /// <summary>1 = le plus urgent. Ordonne l'affichage (G02 § 3).</summary>
    public int Urgence { get; set; }

    /// <summary>Libellé affiché, avec ses variables entre accolades ({echeance}, {reste}…).</summary>
    public required string ModeleLibelle { get; set; }
    public bool ParametrableOrganisation { get; set; }

    /// <summary>Ce que l'organisation peut régler (« délai », « durée »…), quand elle le peut.</summary>
    public string? ObjetParametrage { get; set; }
}
