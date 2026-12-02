namespace Wade.Modules.Referentiels.Domaine;

/// <summary>Un des 70 champs de la fiche de registre (registre-champs.csv, C12).</summary>
public sealed class DefinitionChamp
{
    public required string Id { get; init; }

    /// <summary>Rang dans le CSV : ordre d'affichage dans le bloc.</summary>
    public int Ordre { get; set; }
    public NiveauChamp Niveau { get; set; }

    /// <summary>« commun », ou le code de la seule juridiction qui sert ce champ.</summary>
    public required string Juridiction { get; set; }
    public required string Bloc { get; set; }
    public required string LibelleAffiche { get; set; }
    public TypeChamp Type { get; set; }

    /// <summary>Valeurs possibles d'une liste, d'une tranche, ou colonnes d'un tableau.</summary>
    public List<string> Valeurs { get; set; } = [];

    /// <summary>Origine des valeurs quand elles ne sont pas énumérées (« nomenclature Waɖɛ », « juridictions publiées »…).</summary>
    public string? SourceValeurs { get; set; }
    public bool AlimenteMoteur { get; set; }
    public string? RubriqueSocle { get; set; }
    public string? AideId { get; set; }
    public bool ExportRegistre { get; set; }
    public string? Note { get; set; }
}

/// <summary>Caractère obligatoire d'un champ dans une juridiction (colonnes obligatoire_XX du CSV).</summary>
public sealed class ExigenceChamp
{
    public required string ChampId { get; init; }
    public required string JuridictionCode { get; init; }
    public Exigence Niveau { get; set; }
}
