# Waɖɛ — backend .NET : seeders des données de référence

Solution **.NET 10 (LTS)**, EF Core 10 et PostgreSQL 16, organisée en monolithe modulaire comme le
prévoit `_modélisation/08-architecture-composants.md` : un schéma PostgreSQL par module.

| Projet | Rôle |
|---|---|
| `Wade.SharedKernel` | Contrat des seeders (`ISeeder`), lecture des sources, empreintes |
| `Wade.Infrastructure` | Réglages EF Core communs, synchronisation par clé, JSON canonique |
| `Wade.Modules.Referentiels` | Schéma `referentiel` et ses 5 seeders |
| `Wade.Modules.Pilotage` | Schéma `pilotage` et ses 2 seeders |
| `Wade.Modules.Acces` | Schéma `acces` et le jeu de démonstration |
| `Wade.Seeder` | L'exécutable `wade-seed` : migrations, orchestration, historique (schéma `seed`) |
| `tests/Wade.Seeding.Tests` | 22 tests, dont 20 d'intégration sur un vrai PostgreSQL |

## Les seeders, par partie

| Ordre | Seeder | Source | Charge |
|---|---|---|---|
| 100 | `referentiels.juridictions` | `referentiel-XX.json`, bloc `juridiction` (C01) | Togo, Bénin |
| 110 | `referentiels.versions` | `referentiel-XX.json` entier | Le référentiel de chaque pays, en jsonb, avec son empreinte SHA-256 |
| 120 | `referentiels.champs` | `registre-champs.csv` (C12) | 70 champs, et leur exigence O/R/C par pays (64 au Togo, 66 au Bénin) |
| 130 | `referentiels.bulles` | `bulles-information.json` (D01, D02) | 61 notions du socle, 69 surcharges nationales |
| 140 | `referentiels.cas-recette` | `cas-de-recette-XX.csv` (I01) | 9 cas au Togo, 12 au Bénin |
| 200 | `pilotage.alertes` | `alertes.json` (G02) | AL-01 à AL-13 |
| 210 | `pilotage.parametres` | `donnees/wade/parametres-g07.json` (G07) | 11 paramètres, soit 15 valeurs (globales ou par pays) |
| 900 | `acces.demonstration` | `donnees/demo/demo-acces.json` | Données fictives : 3 organisations, 1 cabinet, 8 utilisateurs, 1 mandat. **Jamais en production.** |

**Aucune valeur métier dans le code** (Notice d'implémentation, § 2). Les fichiers d'AMELEGAL sont
lus **à leur place dans le dépôt** et copiés dans `donnees/amelegal/` à la compilation
(`Wade.Seeder.csproj`). Pour mettre AMELEGAL à jour, il suffit de remplacer le fichier livré.
Pour ouvrir une juridiction, on ajoute ses deux lignes au `.csproj`.

Une seule source est une transcription faite par nous : `parametres-g07.json`. G07 est un livrable
Word, et ses valeurs y sont recopiées avec leur référence. Le seuil d'AIPD et les rappels de
violation sont **contrôlés** contre le référentiel de chaque pays. En cas d'écart, le référentiel
fait foi et l'écart est signalé.

## Règles communes

- **Idempotents.** Une relance sur les mêmes fichiers ne change rien. L'historique (`seed.execution`)
  garde l'empreinte des sources : un seeder dont les sources n'ont pas changé est sauté.
- **Aucune suppression.** Une ligne disparue de la source est signalée, pas effacée, car des fiches
  ou des qualifications peuvent y renvoyer.
- **Une transaction par seeder.** Le premier échec annule ce seeder et arrête les suivants.
- **Versions de référentiel.** Une nouvelle version est chargée *En simulation*. Elle n'est publiée
  qu'avec `--publier` (jamais en production : la publication est un acte attribué, C15). Une version
  publiée est figée : un fichier modifié sans nouveau `meta.version` est refusé.
- **Paramètres.** Une valeur modifiée par un administrateur n'est jamais écrasée.
- **Contrôles d'entrée.** Logigramme cohérent (branches vers des questions ou des régimes existants),
  types et exigences du CSV, cas de recette conformes au logigramme, règles G04 et G05 dans la
  démonstration. Les écarts connus d'AMELEGAL sont signalés sans bloquer.
- **Verrou PostgreSQL.** Deux exécutions simultanées (plusieurs instances au démarrage) se suivent
  au lieu de se chevaucher.

## Utilisation

Prérequis : SDK .NET 10 et PostgreSQL 16. La chaîne de connexion se règle dans `appsettings.json`
ou par la variable `ConnectionStrings__Wade`.

```bash
dotnet run --project src/Wade.Seeder -- tout --demo --publier
```

Cette commande sert à un poste de développement : elle migre, charge les données de référence et
la démonstration, et publie les référentiels. `dotnet run` utilise le profil *Développement*. Hors
de ce profil, l'environnement par défaut est **Production**, qui refuse `--demo` et `--publier`.

```bash
dotnet run --project src/Wade.Seeder -- tout
```

Cette commande sert en recette et en production : migrations et données de référence seulement.

```bash
dotnet run --project src/Wade.Seeder -- executer --verifier
```

Cette commande contrôle une nouvelle livraison d'AMELEGAL sans rien écrire.

```bash
dotnet run --project src/Wade.Seeder -- lister
```

Cette commande liste les seeders et les fichiers qu'ils lisent.

Les options `--forcer` (relancer même sans changement) et `--sources <dossier>` complètent la liste.

## Tests

Les tests d'intégration créent une base neuve par test. Ils sont ignorés, en le disant, si
`WADE_TEST_DB` n'est pas défini :

```bash
WADE_TEST_DB="Host=localhost;Username=wade;Password=wade;Database=postgres" dotnet test src/Wade.slnx
```

## Migrations

```bash
dotnet tool restore
```

```bash
dotnet ef migrations add <Nom> --context ReferentielsDbContext --project src/Wade.Modules.Referentiels --startup-project src/Wade.Seeder --output-dir Persistance/Migrations
```

Les contextes sont `AccesDbContext`, `ReferentielsDbContext`, `PilotageDbContext` et `HistoriqueSeedDbContext`.
