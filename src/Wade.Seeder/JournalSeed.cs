using Microsoft.Extensions.Logging;

namespace Wade.Seeder;

/// <summary>Messages de journal des seeders, générés à la compilation (sans coût quand le niveau est désactivé).</summary>
internal static partial class JournalSeed
{
    [LoggerMessage(1, LogLevel.Information, "Migrations {Contexte} : {Nombre} appliquée(s).")]
    public static partial void Migre(this ILogger journal, string contexte, int nombre);

    [LoggerMessage(2, LogLevel.Information, "{Seeder} : sources inchangées depuis le {Date:u}, sauté.")]
    public static partial void Saute(this ILogger journal, string seeder, DateTimeOffset date);

    [LoggerMessage(3, LogLevel.Error, "{Seeder} : échec, rien n'a été écrit. {Message}")]
    public static partial void Echec(this ILogger journal, string seeder, string message);

    [LoggerMessage(4, LogLevel.Warning, "{Seeder} : {Avertissement}")]
    public static partial void Avertissement(this ILogger journal, string seeder, string avertissement);

    [LoggerMessage(5, LogLevel.Information, "{Seeder} : vérifié ({Bilan}), annulé.")]
    public static partial void Verifie(this ILogger journal, string seeder, string bilan);

    [LoggerMessage(6, LogLevel.Information, "{Seeder} : {Bilan}.")]
    public static partial void Execute(this ILogger journal, string seeder, string bilan);
}
