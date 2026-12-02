using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wade.Modules.Acces;
using Wade.Modules.Pilotage;
using Wade.Modules.Referentiels;
using Wade.Seeder;
using Wade.SharedKernel.Seeding;

const string Aide = """
    wade-seed : charge les données de référence de Waɖɛ depuis les fichiers d'AMELEGAL.

    Usage : wade-seed [commande] [options]

    Commandes :
      tout         Migre la base puis exécute les seeders (par défaut).
      migrer       Applique seulement les migrations.
      executer     Exécute seulement les seeders.
      lister       Liste les seeders et leurs sources.

    Options :
      --demo       Charge aussi les données de démonstration (refusé en production).
      --publier    Publie les versions de référentiel chargées (refusé en production).
      --verifier   Exécute tout puis annule : contrôle les sources sans rien écrire.
      --forcer     Réexécute les seeders même si leurs sources n'ont pas changé.
      --sources D  Dossier des sources (par défaut : donnees/ à côté de l'exécutable).

    Configuration : ConnectionStrings__Wade (variable d'environnement) ou appsettings.json.
    Environnement : DOTNET_ENVIRONMENT (Production interdit --demo et --publier).
    """;

var arguments = args.ToList();
if (arguments.Remove("--aide") | arguments.Remove("--help") | arguments.Remove("-h"))
{
    Console.WriteLine(Aide);
    return 0;
}

var options = new OptionsSeed
{
    Demonstration = arguments.Remove("--demo"),
    PublierReferentiels = arguments.Remove("--publier"),
    Verification = arguments.Remove("--verifier"),
    Forcer = arguments.Remove("--forcer"),
};
string? dossierSources = null;
var iSources = arguments.IndexOf("--sources");
if (iSources >= 0)
{
    if (iSources + 1 >= arguments.Count)
    {
        Console.Error.WriteLine("--sources attend un dossier.");
        return 2;
    }

    dossierSources = arguments[iSources + 1];
    arguments.RemoveRange(iSources, 2);
}

var commande = arguments.Count switch
{
    0 => "tout",
    1 when arguments[0] is "tout" or "migrer" or "executer" or "lister" => arguments[0],
    _ => null,
};
if (commande is null)
{
    Console.Error.WriteLine($"Arguments non reconnus : {string.Join(' ', arguments)}\n\n{Aide}");
    return 2;
}

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { ContentRootPath = AppContext.BaseDirectory });
builder.Logging.AddSimpleConsole(o => { o.SingleLine = true; o.TimestampFormat = "HH:mm:ss "; });
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var dossier = dossierSources ?? config["Seed:Sources"] ?? "donnees";
    return new SourcesSeed(Path.IsPathRooted(dossier) ? dossier : Path.Combine(AppContext.BaseDirectory, dossier));
});
builder.Services.AddSingleton(sp => new OrchestrateurSeed(
    sp.GetRequiredService<IConfiguration>().GetConnectionString("Wade")
        ?? throw new InvalidOperationException("Chaîne de connexion « Wade » absente."),
    sp.GetRequiredService<SourcesSeed>(),
    [.. SeedersReferentiels.Tous(), .. SeedersPilotage.Tous(), .. SeedersAcces.Tous()],
    sp.GetRequiredService<IHostEnvironment>().EnvironmentName,
    sp.GetRequiredService<TimeProvider>(),
    sp.GetRequiredService<ILogger<OrchestrateurSeed>>()));

using var host = builder.Build();
using var annulation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; annulation.Cancel(); };

try
{
    var orchestrateur = host.Services.GetRequiredService<OrchestrateurSeed>();
    var sources = host.Services.GetRequiredService<SourcesSeed>();
    if (commande == "lister")
    {
        foreach (var s in orchestrateur.Seeders)
        {
            Console.WriteLine($"{s.Ordre,4}  {s.Nom}{(s.DemonstrationSeulement ? "  (démonstration)" : string.Empty)}");
            foreach (var f in s.Sources(sources))
            {
                Console.WriteLine($"        {f}");
            }
        }

        return 0;
    }

    if (commande is "tout" or "migrer")
    {
        await orchestrateur.MigrerAsync(annulation.Token);
    }

    if (commande is "tout" or "executer")
    {
        var bilans = await orchestrateur.ExecuterAsync(options, annulation.Token);
        Console.WriteLine();
        Console.WriteLine($"{"Seeder",-28} {"État",-9} {"Créés",6} {"Modifiés",9} {"Inchangés",10} {"Avert.",7}");
        foreach (var b in bilans)
        {
            var r = b.Resultat;
            Console.WriteLine($"{b.Seeder,-28} {b.Etat,-9} {r?.Crees,6} {r?.Modifies,9} {r?.Inchanges,10} {r?.Avertissements.Count,7}");
        }
    }

    return 0;
}
catch (SeedException ex)
{
    Console.Error.WriteLine($"\nÉchec du chargement : {ex.Message}");
    return 1;
}
