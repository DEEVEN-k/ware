namespace Wade.Modules.Referentiels.Domaine;

/// <summary>Le jeu de bulles chargé (bloc « meta » de bulles-information.json).</summary>
public sealed class JeuBulles
{
    public required string Version { get; init; }
    public DateOnly? Date { get; set; }
    public required string ReserveInterpretation { get; set; }
    public required string RegleHeritage { get; set; }
    public required string Empreinte { get; set; }
}

/// <summary>Une notion du socle commun des bulles d'information (D01, D02, bulles-information.json).</summary>
public sealed class Bulle
{
    public required string Id { get; init; }
    public int Ordre { get; set; }
    public required string Domaine { get; set; }
    public required string Libelle { get; set; }

    /// <summary>Notion déterminante pour le moteur : sa bulle est obligatoire pour publier une juridiction.</summary>
    public bool Determinante { get; set; }
    public List<string> Champs { get; set; } = [];
    public required string Definition { get; set; }
    public List<string> Exemples { get; set; } = [];
    public string? ContreExemple { get; set; }
    public required string Consequence { get; set; }
    public bool FicheDeveloppee { get; set; }
}

/// <summary>
/// Surcharge nationale d'une bulle. Règle d'héritage du fichier : un élément non surchargé reprend le socle ;
/// une référence surchargée à null signifie « servie sans référence de texte ».
/// </summary>
public sealed class SurchargeBulle
{
    public required string BulleId { get; init; }
    public required string JuridictionCode { get; init; }

    /// <summary>Vrai si la surcharge fixe la référence, même à null.</summary>
    public bool ReferenceSurchargee { get; set; }
    public string? Reference { get; set; }
    public string? Definition { get; set; }
    public string? Consequence { get; set; }
}
