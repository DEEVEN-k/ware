using System.Text.Json;

namespace Wade.Modules.Referentiels.Domaine;

/// <summary>
/// Une version du référentiel d'une juridiction. Le JSON d'AMELEGAL est conservé tel quel (jsonb) :
/// le moteur le désérialise en lecture seule. Une version publiée est immuable (C15) : toute
/// modification de son contenu exige un nouveau numéro de version.
/// </summary>
public sealed class ReferentielVersion
{
    public Guid Id { get; init; }
    public required string JuridictionCode { get; init; }
    public required string Numero { get; init; }
    public StatutReferentiel Statut { get; set; }
    public DateOnly DateVersion { get; set; }
    public DateTimeOffset ChargeLe { get; set; }
    public DateTimeOffset? PublieLe { get; set; }
    public Guid? PubliePar { get; set; }
    public string? Avertissement { get; set; }
    public required JsonDocument Contenu { get; set; }

    /// <summary>SHA-256 du fichier source : prouve quel fichier a été chargé.</summary>
    public required string Empreinte { get; set; }

    public bool EstFigee => Statut is StatutReferentiel.Publie or StatutReferentiel.Remplace;
}
