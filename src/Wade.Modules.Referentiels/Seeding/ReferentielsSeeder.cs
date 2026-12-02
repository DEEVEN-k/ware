using Wade.Infrastructure.Persistance;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Wade.Modules.Referentiels.Domaine;
using Wade.Modules.Referentiels.Persistance;
using Wade.SharedKernel;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels.Seeding;

/// <summary>
/// Les versions de référentiel : le JSON de chaque pays, conservé tel quel et contrôlé à l'entrée.
/// </summary>
/// <remarks>
/// Règles (C15, Notice § 2) :
/// <list type="bullet">
/// <item>une version nouvelle est chargée « En simulation » ; elle n'est publiée que sur demande expresse ;</item>
/// <item>une version non publiée dont le fichier a changé est rechargée ;</item>
/// <item>une version publiée est figée : un fichier modifié sans changer meta.version est refusé ;</item>
/// <item>publier une version fait passer la précédente au statut « Remplacé ».</item>
/// </list>
/// </remarks>
public sealed class ReferentielsSeeder : ISeeder
{
    public string Nom => "referentiels.versions";
    public int Ordre => 110;

    public IReadOnlyList<string> Sources(SourcesSeed sources) =>
        [.. sources.Juridictions().Select(SourcesSeed.Referentiel)];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        await using var db = await contexte.OuvrirAsync(ReferentielsDbContext.Creer, annulation);
        var r = new ResultatSeed();

        foreach (var code in contexte.Sources.Juridictions())
        {
            var fichier = SourcesSeed.Referentiel(code);
            var texte = contexte.Sources.LireTexte(fichier);
            var empreinte = contexte.Sources.Empreinte(fichier);
            var contenu = JsonDocument.Parse(texte);
            var meta = JsonSource.Objet(contenu.RootElement, "meta", fichier);
            var numero = JsonSource.Texte(meta, "version", fichier);
            ControleStructure.Verifier(contenu.RootElement, code, fichier, r);

            var version = await db.Versions.SingleOrDefaultAsync(v => v.JuridictionCode == code && v.Numero == numero, annulation);
            if (version is null)
            {
                version = new ReferentielVersion
                {
                    Id = Guid.CreateVersion7(contexte.Maintenant),
                    JuridictionCode = code,
                    Numero = numero,
                    Statut = StatutReferentiel.EnSimulation,
                    DateVersion = JsonSource.Date(meta, "date", fichier),
                    ChargeLe = contexte.Maintenant,
                    Avertissement = JsonSource.TexteOuNull(meta, "avertissement"),
                    Contenu = contenu,
                    Empreinte = empreinte,
                };
                db.Versions.Add(version);
                r.Cree();
            }
            else if (version.Empreinte == empreinte)
            {
                contenu.Dispose();
                r.Inchange();
            }
            else if (version.EstFigee)
            {
                throw new SeedException(
                    $"{fichier} : la version {numero} de {code} est {version.Statut} et ne peut plus changer (C15). " +
                    "Le fichier a été modifié : incrémenter meta.version pour charger une nouvelle version.");
            }
            else
            {
                version.Contenu = contenu;
                version.Empreinte = empreinte;
                version.DateVersion = JsonSource.Date(meta, "date", fichier);
                version.Avertissement = JsonSource.TexteOuNull(meta, "avertissement");
                version.ChargeLe = contexte.Maintenant;
                r.Modifie();
            }

            if (contexte.Options.PublierReferentiels && version.Statut != StatutReferentiel.Publie)
            {
                await PublierAsync(db, version, contexte, annulation);
                r.Modifie();
            }
        }

        await db.SaveChangesAsync(annulation);
        return r;
    }

    private static async Task PublierAsync(ReferentielsDbContext db, ReferentielVersion version, ContexteSeed contexte, CancellationToken annulation)
    {
        if (version.Statut == StatutReferentiel.Remplace)
        {
            throw new SeedException($"La version {version.Numero} de {version.JuridictionCode} a été remplacée : elle ne peut pas être republiée.");
        }

        var publiee = await db.Versions.SingleOrDefaultAsync(
            v => v.JuridictionCode == version.JuridictionCode && v.Statut == StatutReferentiel.Publie, annulation);
        if (publiee is not null)
        {
            publiee.Statut = StatutReferentiel.Remplace;

            // L'index « une seule publiée » est vérifié ligne par ligne : on écrit le remplacement d'abord.
            await db.SaveChangesAsync(annulation);
        }

        version.Statut = StatutReferentiel.Publie;
        version.PublieLe = contexte.Maintenant;
        version.PubliePar = Systeme.SeedId;
    }
}
