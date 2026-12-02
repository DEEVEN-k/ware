using System.Text.Json;

namespace Wade.Modules.Pilotage.Domaine;

/// <summary>Niveau d'application d'un paramètre ; le plus précis l'emporte (G07).</summary>
public enum PorteeParametre
{
    Global,
    Juridiction,
    Organisation,
}

/// <summary>Qui peut modifier un paramètre (G07, colonne « Modifiable par »).</summary>
public enum AdministrateurParametre
{
    BackOffice,
    AdministrateurOrganisation,
}

/// <summary>
/// Un paramètre administrable (G07). Aucune de ces valeurs ne figure dans le code : la valeur par
/// défaut est chargée au niveau global ou par juridiction, puis l'administrateur habilité la change.
/// </summary>
public sealed class Parametre
{
    /// <summary>Cible des valeurs globales (la clé primaire n'admet pas null).</summary>
    public const string CibleGlobale = "*";

    public required string Cle { get; init; }
    public PorteeParametre Portee { get; init; }

    /// <summary>« * » au niveau global, le code de juridiction, ou l'identifiant de l'organisation.</summary>
    public required string Cible { get; init; }
    public required string Libelle { get; set; }
    public required JsonDocument Valeur { get; set; }

    /// <summary>Niveau le plus fin auquel la valeur peut être redéfinie.</summary>
    public PorteeParametre NiveauAdministration { get; set; }
    public AdministrateurParametre ModifiablePar { get; set; }
    public required string Source { get; set; }
    public Guid ModifieParId { get; set; }
    public DateTimeOffset ModifieLe { get; set; }
}
