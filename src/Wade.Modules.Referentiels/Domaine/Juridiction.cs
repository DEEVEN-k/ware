namespace Wade.Modules.Referentiels.Domaine;

/// <summary>Un pays couvert (Togo, Bénin). Source : bloc « juridiction » du référentiel du pays (C01).</summary>
public sealed class Juridiction
{
    public required string Code { get; init; }
    public required string Nom { get; set; }
    public required string NomOfficiel { get; set; }
    public required string Langue { get; set; }
    public string? SocleRegional { get; set; }
    public bool HeriteDuSocle { get; set; }
}
