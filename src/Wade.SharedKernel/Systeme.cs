namespace Wade.SharedKernel;

/// <summary>Acteurs techniques, désignés par un identifiant stable dans les colonnes « modifié par ».</summary>
public static class Systeme
{
    /// <summary>Le chargement initial des données de référence (seeders). Jamais un compte de connexion.</summary>
    public static readonly Guid SeedId = new("5eed0000-0000-0000-0000-000000000001");
}
