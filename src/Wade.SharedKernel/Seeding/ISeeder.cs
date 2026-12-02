namespace Wade.SharedKernel.Seeding;

/// <summary>
/// Charge une partie des données de référence en base, depuis les fichiers d'AMELEGAL.
/// </summary>
/// <remarks>
/// Contrat commun à tous les seeders :
/// <list type="bullet">
/// <item><b>Aucune valeur métier dans le code</b> : tout vient d'un fichier source (Notice d'implémentation, § 2).</item>
/// <item><b>Idempotent</b> : une seconde exécution sur les mêmes fichiers ne change rien.</item>
/// <item><b>Jamais de suppression</b> : une ligne disparue de la source est signalée, pas effacée,
/// car des fiches ou des qualifications peuvent y renvoyer.</item>
/// <item><b>Échec bruyant</b> : une donnée source inattendue arrête le seeder, dont la transaction est annulée.</item>
/// </list>
/// </remarks>
public interface ISeeder
{
    /// <summary>Nom stable, sous la forme « module.partie ». Sert de clé dans l'historique.</summary>
    string Nom { get; }

    /// <summary>Ordre d'exécution. Un seeder ne dépend que de seeders d'ordre inférieur.</summary>
    int Ordre { get; }

    /// <summary>
    /// Révision de la logique du seeder. À incrémenter quand le code change la façon de charger :
    /// le seeder est alors réexécuté même si ses sources n'ont pas changé.
    /// </summary>
    int Revision => 1;

    /// <summary>Vrai pour les données de démonstration, refusées en production.</summary>
    bool DemonstrationSeulement => false;

    /// <summary>Fichiers lus, relatifs à la racine des sources. Leur empreinte décide de la réexécution.</summary>
    IReadOnlyList<string> Sources(SourcesSeed sources);

    Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation);
}
