using Wade.SharedKernel.Seeding;

namespace Wade.Seeding.Tests;

/// <summary>Chargement complet, idempotence et mode vérification, sur les vrais fichiers d'AMELEGAL.</summary>
public sealed class ChargementTests : BasePostgres
{
    [FactPostgres]
    public async Task Charge_toutes_les_donnees_de_reference_attendues()
    {
        var bilans = await Executer();

        Assert.All(bilans, b => Assert.Equal("exécuté", b.Etat));
        Assert.Equal(2, await Compter("select count(*) from referentiel.juridiction"));
        Assert.Equal(2, await Compter("select count(*) from referentiel.version where statut = 'EnSimulation'"));
        Assert.Equal(70, await Compter("select count(*) from referentiel.definition_champ"));
        Assert.Equal(64, await Compter("select count(*) from referentiel.exigence_champ where juridiction_code = 'TG'"));
        Assert.Equal(66, await Compter("select count(*) from referentiel.exigence_champ where juridiction_code = 'BJ'"));
        Assert.Equal(61, await Compter("select count(*) from referentiel.bulle"));
        Assert.Equal(69, await Compter("select count(*) from referentiel.surcharge_bulle"));
        Assert.Equal(9, await Compter("select count(*) from referentiel.cas_recette where juridiction_code = 'TG'"));
        Assert.Equal(12, await Compter("select count(*) from referentiel.cas_recette where juridiction_code = 'BJ'"));
        Assert.Equal(13, await Compter("select count(*) from pilotage.definition_alerte"));
        Assert.Equal(15, await Compter("select count(*) from pilotage.parametre"));

        // Sans --demo, aucune donnée de démonstration.
        Assert.Equal(0, await Compter("select count(*) from acces.organisation"));
    }

    [FactPostgres]
    public async Task Le_contenu_charge_reprend_fidelement_les_sources()
    {
        await Executer();

        // Le référentiel est conservé tel quel : régimes et question d'entrée.
        Assert.Equal("5", await Lire("select jsonb_array_length(contenu->'regimes') from referentiel.version where juridiction_code = 'TG'"));
        Assert.Equal("BJ-Q1", await Lire("select contenu->'logigramme'->>'entree' from referentiel.version where juridiction_code = 'BJ'"));

        // Le CSV : type, tranches, ordre d'affichage, caractère obligatoire par pays.
        Assert.Equal("Tranche", await Lire("select type from referentiel.definition_champ where id = 't.volume_personnes'"));
        Assert.Equal("1 000 à 9 999", await Lire("select valeurs[3] from referentiel.definition_champ where id = 't.volume_personnes'"));
        Assert.Equal("org.denomination", await Lire("select id from referentiel.definition_champ order by ordre limit 1"));
        Assert.Equal("Recommande", await Lire("select niveau from referentiel.exigence_champ where champ_id = 'org.identifiant_fiscal' and juridiction_code = 'TG'"));

        // Une référence surchargée à null est distinguée d'une référence non surchargée.
        Assert.Equal(await Compter("select count(*) from referentiel.surcharge_bulle where reference_surchargee"),
            await Compter("select count(*) from referentiel.surcharge_bulle where reference is not null")
            + await Compter("select count(*) from referentiel.surcharge_bulle where reference_surchargee and reference is null"));

        // Les alertes : urgence et canal.
        Assert.Equal("ApplicationEtCourriel", await Lire("select canal from pilotage.definition_alerte where code = 'AL-01'"));
        Assert.Equal("1", await Lire("select urgence from pilotage.definition_alerte where code = 'AL-01'"));
        Assert.Equal("délai", await Lire("select objet_parametrage from pilotage.definition_alerte where code = 'AL-03'"));

        // Les paramètres : par juridiction quand G07 le prévoit, valeur du référentiel.
        Assert.Equal("10000", await Lire("select valeur::text from pilotage.parametre where cle = 'aipd.seuil_volume_personnes' and cible = 'BJ'"));
        Assert.Equal("\"P12M\"", await Lire("select valeur::text from pilotage.parametre where cle = 'revue.periode' and portee = 'Global'"));
    }

    [FactPostgres]
    public async Task Signale_les_ecarts_connus_des_livrables_sans_bloquer()
    {
        var bilans = await Executer();
        var avertissements = bilans.SelectMany(b => b.Resultat!.Avertissements).ToList();

        // Écart relevé dans le résumé des fichiers : deux bulles citées par le CSV n'existent pas.
        Assert.Contains(avertissements, a => a.Contains("categorie_donnees", StringComparison.Ordinal));
        Assert.Contains(avertissements, a => a.Contains("droits_personnes", StringComparison.Ordinal));

        // Écart 1 du dossier de modélisation : les questions citent des champs « blocN.x ».
        Assert.Contains(avertissements, a => a.Contains("blocN.x", StringComparison.Ordinal));
    }

    [FactPostgres]
    public async Task Une_seconde_execution_saute_tout_et_une_execution_forcee_ne_change_rien()
    {
        await Executer();

        var seconde = await Executer();
        Assert.All(seconde, b => Assert.Equal("sauté", b.Etat));

        var forcee = await Executer(new OptionsSeed { Forcer = true });
        Assert.All(forcee, b =>
        {
            Assert.Equal("exécuté", b.Etat);
            Assert.Equal(0, b.Resultat!.Crees);
            Assert.Equal(0, b.Resultat.Modifies);
        });
    }

    [FactPostgres]
    public async Task Le_mode_verification_controle_tout_et_n_ecrit_rien()
    {
        var bilans = await Executer(new OptionsSeed { Verification = true, Demonstration = true });

        Assert.All(bilans, b => Assert.Equal("vérifié", b.Etat));
        Assert.True(bilans.Single(b => b.Seeder == "referentiels.champs").Resultat!.Crees > 0);
        Assert.Equal(0, await Compter("select count(*) from referentiel.juridiction"));
        Assert.Equal(0, await Compter("select count(*) from acces.utilisateur"));
        Assert.Equal(0, await Compter("select count(*) from seed.execution"));
    }

    [FactPostgres]
    public async Task Un_fichier_source_modifie_relance_seulement_les_seeders_qui_le_lisent()
    {
        var sources = CopierSources();
        await Executer(sources: sources);

        var csv = Path.Combine(sources, "amelegal/commun/registre-champs.csv");
        File.WriteAllText(csv, File.ReadAllText(csv).Replace("Dénomination de l'organisme", "Dénomination de l'organisme déclarant", StringComparison.Ordinal));
        var bilans = await Executer(sources: sources);

        Assert.Equal("exécuté", bilans.Single(b => b.Seeder == "referentiels.champs").Etat);
        Assert.Equal(1, bilans.Single(b => b.Seeder == "referentiels.champs").Resultat!.Modifies);
        Assert.Equal("sauté", bilans.Single(b => b.Seeder == "pilotage.alertes").Etat);
        Assert.Equal("Dénomination de l'organisme déclarant", await Lire("select libelle_affiche from referentiel.definition_champ where id = 'org.denomination'"));
    }
}
