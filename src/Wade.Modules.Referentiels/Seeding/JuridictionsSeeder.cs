using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Domaine;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>Les juridictions, lues dans le bloc « juridiction » de chaque référentiel (C01).</summary>
public sealed class JuridictionsSeeder : ISeeder
{
    public string Nom => "referentiels.juridictions";
    public int Ordre => 100;

    public IReadOnlyList<string> Sources(SourcesSeed sources) =>
        [.. sources.Juridictions().Select(SourcesSeed.Referentiel)];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        var attendues = new List<Juridiction>();
        foreach (var code in contexte.Sources.Juridictions())
        {
            var fichier = SourcesSeed.Referentiel(code);
            using var doc = contexte.Sources.LireJson(fichier);
            var j = JsonSource.Objet(doc.RootElement, "juridiction", fichier);
            var codeDeclare = JsonSource.Texte(j, "code", fichier);
            if (codeDeclare != code)
            {
                throw new SeedException($"{fichier} : le référentiel déclare la juridiction « {codeDeclare} » mais il est rangé sous « {code} ».");
            }

            attendues.Add(new Juridiction
            {
                Code = code,
                Nom = JsonSource.Texte(j, "nom", fichier),
                NomOfficiel = JsonSource.Texte(j, "nom_officiel", fichier),
                Langue = JsonSource.Texte(j, "langue", fichier),
                SocleRegional = JsonSource.TexteOuNull(j, "socle_regional"),
                HeriteDuSocle = JsonSource.Booleen(j, "herite_du_socle"),
            });
        }

        if (attendues.Count == 0)
        {
            throw new SeedException("Aucune juridiction trouvée dans les sources (dossier amelegal/).");
        }

        await using var db = await contexte.OuvrirAsync(ReferentielsDbContext.Creer, annulation);
        var r = new ResultatSeed();
        await Synchronisation.SynchroniserAsync(db, db.Juridictions, attendues, x => x.Code,
            x => new { x.Nom, x.NomOfficiel, x.Langue, x.SocleRegional, x.HeriteDuSocle }, r, "Juridiction", annulation);
        await db.SaveChangesAsync(annulation);
        return r;
    }
}
