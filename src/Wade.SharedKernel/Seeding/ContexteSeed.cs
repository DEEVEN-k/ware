using System.Data.Common;
using Microsoft.Extensions.Logging;

namespace Wade.SharedKernel.Seeding;

/// <summary>
/// Ce que reçoit un seeder : la connexion et la transaction ouvertes pour lui, les sources, les options.
/// Chaque module crée son propre DbContext sur cette connexion : un seeder n'écrit que dans les
/// tables de son module, et tout est annulé ensemble en cas d'erreur ou en mode vérification.
/// </summary>
public sealed record ContexteSeed(
    DbConnection Connexion,
    DbTransaction Transaction,
    SourcesSeed Sources,
    OptionsSeed Options,
    TimeProvider Horloge,
    ILogger Journal)
{
    public DateTimeOffset Maintenant => Horloge.GetUtcNow();
}
