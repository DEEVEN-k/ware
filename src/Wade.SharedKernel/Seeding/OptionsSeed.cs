namespace Wade.SharedKernel.Seeding;

/// <summary>Options d'une exécution des seeders.</summary>
public sealed record OptionsSeed
{
    /// <summary>Charge aussi les données de démonstration (refusé en production).</summary>
    public bool Demonstration { get; init; }

    /// <summary>
    /// Publie les versions de référentiel chargées. Par défaut elles restent « En simulation » :
    /// la publication est un acte explicite, horodaté et attribué (livrable C15), que le seeder
    /// n'accomplit pas à la place d'AMELEGAL, sauf demande expresse (environnement de démonstration).
    /// </summary>
    public bool PublierReferentiels { get; init; }

    /// <summary>Exécute tout, puis annule : vérifie les sources sans rien écrire.</summary>
    public bool Verification { get; init; }

    /// <summary>Réexécute même les seeders dont les sources n'ont pas changé.</summary>
    public bool Forcer { get; init; }
}
