using Wade.SharedKernel;
using Wade.SharedKernel.Seeding;

namespace Wade.Seeding.Tests;

/// <summary>Les règles que les seeders doivent faire respecter.</summary>
public sealed class ReglesTests : BasePostgres
{
    [FactPostgres]
    public async Task Une_valeur_changee_par_un_administrateur_n_est_jamais_ecrasee()
    {
        await Executer();
        await ExecuterSql($"update pilotage.parametre set valeur = '\"P3M\"', modifie_par_id = '{Guid.NewGuid()}' where cle = 'revue.periode'");

        var bilans = await Executer(new OptionsSeed { Forcer = true });

        Assert.Equal("\"P3M\"", await Lire("select valeur::text from pilotage.parametre where cle = 'revue.periode'"));
        Assert.Contains(bilans.Single(b => b.Seeder == "pilotage.parametres").Resultat!.Avertissements,
            a => a.Contains("revue.periode", StringComparison.Ordinal));
    }

    [FactPostgres]
    public async Task Une_version_publiee_est_figee_et_un_fichier_modifie_sans_nouveau_numero_est_refuse()
    {
        var sources = CopierSources();
        await Executer(new OptionsSeed { PublierReferentiels = true }, sources);
        var empreinte = await Lire("select empreinte from referentiel.version where juridiction_code = 'TG'");

        var fichier = Path.Combine(sources, "amelegal/TG/referentiel.json");
        File.WriteAllText(fichier, File.ReadAllText(fichier).Replace("\"Pas de formalité\"", "\"Aucune formalité\"", StringComparison.Ordinal));

        var erreur = await Assert.ThrowsAsync<SeedException>(() => Executer(sources: sources));
        Assert.Contains("incrémenter meta.version", erreur.Message, StringComparison.Ordinal);
        Assert.Equal(empreinte, await Lire("select empreinte from referentiel.version where juridiction_code = 'TG'"));
    }

    [FactPostgres]
    public async Task Publier_une_nouvelle_version_remplace_la_precedente()
    {
        var sources = CopierSources();
        await Executer(new OptionsSeed { PublierReferentiels = true }, sources);

        var fichier = Path.Combine(sources, "amelegal/TG/referentiel.json");
        File.WriteAllText(fichier, File.ReadAllText(fichier).Replace("\"version\": \"1.0\"", "\"version\": \"1.1\"", StringComparison.Ordinal));
        await Executer(new OptionsSeed { PublierReferentiels = true }, sources);

        Assert.Equal("Remplace", await Lire("select statut from referentiel.version where juridiction_code = 'TG' and numero = '1.0'"));
        Assert.Equal("Publie", await Lire("select statut from referentiel.version where juridiction_code = 'TG' and numero = '1.1'"));
        Assert.Equal(Systeme.SeedId.ToString(), await Lire("select publie_par from referentiel.version where numero = '1.1'"));
        Assert.Equal(1, await Compter("select count(*) from referentiel.version where juridiction_code = 'TG' and statut = 'Publie'"));
    }

    [FactPostgres]
    public async Task Une_nouvelle_version_non_publiee_reste_en_simulation()
    {
        await Executer();
        Assert.Equal(0, await Compter("select count(*) from referentiel.version where statut = 'Publie' or publie_le is not null"));
    }

    [FactPostgres]
    public async Task La_demonstration_et_la_publication_sont_refusees_en_production()
    {
        var demo = await Assert.ThrowsAsync<SeedException>(() => Executer(new OptionsSeed { Demonstration = true }, environnement: "Production"));
        Assert.Contains("production", demo.Message, StringComparison.Ordinal);
        await Assert.ThrowsAsync<SeedException>(() => Executer(new OptionsSeed { PublierReferentiels = true }, environnement: "Production"));

        // En production, les données de référence se chargent normalement.
        var bilans = await Executer(environnement: "Production");
        Assert.DoesNotContain(bilans, b => b.Seeder == "acces.demonstration");
    }

    [FactPostgres]
    public async Task Une_source_invalide_annule_son_seeder_et_arrete_les_suivants()
    {
        var sources = CopierSources();
        var csv = Path.Combine(sources, "amelegal/commun/registre-champs.csv");
        File.WriteAllText(csv, File.ReadAllText(csv).Replace(";Dénomination de l'organisme;texte;", ";Dénomination de l'organisme;texte riche;", StringComparison.Ordinal));

        var erreur = await Assert.ThrowsAsync<SeedException>(() => Executer(sources: sources));

        Assert.Contains("type inconnu « texte riche »", erreur.Message, StringComparison.Ordinal);
        Assert.Equal(2, await Compter("select count(*) from referentiel.juridiction"));      // seeders précédents validés
        Assert.Equal(0, await Compter("select count(*) from referentiel.definition_champ")); // celui-ci annulé
        Assert.Equal(0, await Compter("select count(*) from pilotage.definition_alerte"));   // les suivants non exécutés
    }

    [FactPostgres]
    public async Task Un_logigramme_menant_a_un_regime_inconnu_est_refuse()
    {
        var sources = CopierSources();
        var fichier = Path.Combine(sources, "amelegal/BJ/referentiel.json");
        File.WriteAllText(fichier, File.ReadAllText(fichier).Replace("\"cible\": \"BJ-DOMESTIQUE\"", "\"cible\": \"BJ-INEXISTANT\"", StringComparison.Ordinal));

        var erreur = await Assert.ThrowsAsync<SeedException>(() => Executer(sources: sources));
        Assert.Contains("BJ-INEXISTANT", erreur.Message, StringComparison.Ordinal);
    }

    [FactPostgres]
    public async Task La_demonstration_respecte_les_regles_d_acces()
    {
        var bilans = await Executer(new OptionsSeed { Demonstration = true });

        Assert.Equal(27, bilans.Single(b => b.Seeder == "acces.demonstration").Resultat!.Crees);
        Assert.Equal("{AdministrateurOrganisation,Correspondant}", await Lire("select roles::text from acces.membre_organisation where utilisateur_id = 'd0000000-0000-4000-8000-000000000301'"));
        Assert.Equal("Actif", await Lire("select statut from acces.mandat"));
    }

    [FactPostgres]
    public async Task Une_demonstration_qui_enfreint_G04_est_refusee()
    {
        var sources = CopierSources();
        var fichier = Path.Combine(sources, "demo/demo-acces.json");

        // Le consultant référent du cabinet devient aussi membre de la SARL : double rattachement.
        File.WriteAllText(fichier, File.ReadAllText(fichier).Replace(
            "{ \"utilisateurId\": \"d0000000-0000-4000-8000-000000000104\", \"roles\": [\"LecteurAuditeur\"] }",
            "{ \"utilisateurId\": \"d0000000-0000-4000-8000-000000000202\", \"roles\": [\"LecteurAuditeur\"] }",
            StringComparison.Ordinal));

        var erreur = await Assert.ThrowsAsync<SeedException>(() => Executer(new OptionsSeed { Demonstration = true }, sources));
        Assert.Contains("plusieurs rattachements (G04)", erreur.Message, StringComparison.Ordinal);
        Assert.Equal(0, await Compter("select count(*) from acces.utilisateur"));
    }
}
