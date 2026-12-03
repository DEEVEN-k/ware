# Traitement, fiche de traitement, registre : citations exactes de la documentation AMELEGAL

Ce document reprend, sans reformulation, ce que les livrables d'AMELEGAL disent de trois notions :
le traitement, la fiche de traitement (aussi appelée fiche de registre) et le registre.
Chaque citation porte sa source.

Chemins des sources :

- C04, C12, D04, E01, E02, F02 : `01 Togo/01 Livrables Togo/` et `02 Bénin/01 Livrables Bénin/`
- G03, G04 : `00 Commun aux deux pays/02 Livrables communs/G - Règles de gestion/`
- H01, H04, H09 : `00 Commun aux deux pays/02 Livrables communs/H - Contenus éditoriaux et juridiques/`
- Notice, `registre-champs.csv`, `bulles-information.json` : `00 Commun aux deux pays/02 Livrables communs/_spécifications développeur/`
- Cartographie v3 : `00 Commun aux deux pays/00 Références du projet/`

---

## 1. Le traitement

> **Traitement** | Toute opération portant sur des données à caractère personnel, qu'elle soit automatisée ou non. La collecte, l'enregistrement, la consultation, la modification, la communication, l'archivage et l'effacement sont autant de traitements. | art. 4
> — D04 Glossaire consolidé, Togo (au Bénin, même définition)

> « definition » : Toute opération portant sur des données à caractère personnel, qu'elle soit automatisée ou non. […]
> « exemples » : Tenir un fichier de paie. Filmer un hall d'accueil. Envoyer une lettre d'information à une liste d'abonnés.
> « contre_exemple » : Consulter un annuaire papier sans en extraire ni en réutiliser une information ne constitue pas, à soi seul, un traitement au sens de la loi.
> « consequence » : **Chaque traitement fait l'objet d'une fiche distincte au registre et d'une qualification propre.**
> — `bulles-information.json`, bulle `traitement` (champ rattaché : `t.description`)

> Premièrement, une compétence, une fonction ou un service ne constitue pas un traitement. Seule est retenue l'opération qui met en œuvre des données relatives à une personne physique identifiée ou identifiable.
> — Cartographie v3, « Objet et méthode »

> **Finalité** | L'objectif poursuivi par le traitement, énoncé de manière précise et compréhensible. La finalité commande tout le reste : les données à collecter, les personnes qui y accèdent et la durée de conservation.
> — D04

> **Responsable de traitement** | La personne ou l'organisme qui décide pourquoi et comment les données sont traitées. C'est lui qui répond des obligations légales, même lorsqu'il confie l'exécution à un prestataire.
> — D04

## 2. La fiche de traitement (fiche de registre)

### Ce qu'elle est

> Le fichier registre-champs.csv porte le modèle de données de la fiche de traitement. […]
> — Notice d'implémentation du référentiel, § 6 « Champs du registre »

> niveau | organisation ou traitement. Les champs de niveau organisation sont saisis une fois et repris dans chaque fiche
> bloc | bloc d'affichage de la fiche, conformément à l'article 26.2 du cahier des charges
> — Notice d'implémentation, description des colonnes de `registre-champs.csv`

> Registre des traitements | Documentez chaque traitement dans une fiche structurée, complète au regard des exigences de votre juridiction et exportable au format attendu par l'autorité.
> — H01

### Son gabarit imprimable

> La fiche imprimable reprend l'ordre des sections du modèle de l'autorité, complété des mentions propres à Waɖɛ. Une fiche par page, à l'identité Waɖɛ.
> — E01 Fiche de registre, § 1 (Togo et Bénin)

Le corps de la fiche suit, dans E01, les sections du modèle de l'autorité :

1. Informations sur l'organisme (N° NIF au Togo, N° IFU au Bénin, RCCM)
2. Coordonnées du responsable
3. Nom et coordonnées du délégué
4. Activité (Code Activité, Dénomination, Date de création, Finalités, Fondement juridique)
5. Principes relatifs au traitement
6. Données traitées
7. Cibles et personnes concernées
8. Durées de conservation
9. Liste des personnes ayant accès
10. Communication à d'autres organismes
11. Transfert vers un pays tiers
12. Mesures de sécurité

E01 y ajoute les « Champs propres à Waɖɛ ».

> 4. Pied de fiche
> Régime de formalité déterminé, motifs et juridiction appliquée
> Mention du besoin d'analyse d'impact et de son fondement
> Réserve d'interprétation de l'article 12 du cahier des charges
> Emplacement de signature du correspondant ou délégué
> Emplacement de visa du responsable de traitement
> — E01, § 4

### Son cycle de vie

> Fiche de traitement | Brouillon, Soumise à qualification, Qualifiée, Visée, Publiée au registre, À réviser, Archivée
> — G03

> Une modification substantielle d'une fiche publiée la fait passer À réviser et, dans les juridictions qui l'exigent, ouvre une nouvelle déclaration.
> — G03

> 1 | Brouillon | Contributeur métier ou consultant contributeur | Saisie libre, enregistrement automatique, aucun contrôle bloquant. La fiche n'apparaît pas au registre publié.
> 2 | Soumise à qualification | Contributeur | Contrôle de complétude des champs obligatoires, notification au correspondant, fiche non modifiable par le contributeur sauf renvoi.
> 3 | Qualifiée | Correspondant ou consultant référent | Le régime est arrêté et motivé, le besoin d'analyse d'impact statué, les écarts engendrent des tâches. Renvoi possible avec motif.
> 5 | **Publiée au registre** | Correspondant | La fiche intègre le registre opposable, alimente l'indice et devient exportable.
> — G04, § 4 « Circuit de validation » (l'étape 4 « Visée » n'est pas reprise ici)

### Les fiches types et les modèles

> Le registre type de la juridiction, produit par AMELEGAL et versé au dossier Sources et référentiels, compte 156 fiches. Il constitue la matière première des modèles sectoriels : chaque modèle est une fiche de ce registre, pré-remplie et rattachée à un secteur.
> — F02 Togo, § 1 (Bénin : « compte 139 fiches »)

> Référentiel des fiches modèles de registre
> — Cartographie v3, sous-titre

## 3. Le registre

### Le terme

> registre | registre des activités de traitement
> — C04 Terminologie, Togo et Bénin (clé `registre`, libellé retenu)

> Registre | registre des traitements ; registre des activités de traitement | modèle registre des traitements ; registre APDP ; fiche de traitement
> — H09 Éléments de référencement (mots-clés)

### Sa composition

> Le registre de Waɖɛ repose sur un socle commun de champs arrêté par AMELEGAL, en douze rubriques, dont l'origine est documentée dans la notice d'implémentation du dossier commun. Les mentions exigées par la loi n° 2019-014 et les champs qu'appelle le moteur de qualification s'y ajoutent, sans en retrancher aucune.
> — C12 Registre, Togo, § 1 « Socle retenu » (repris en E01 Togo)

> Le registre de Waɖɛ reprend intégralement le modèle de registre des activités de traitement publié par l'APDP : ses douze sections et l'ensemble des colonnes de ses tableaux y figurent, sans retranchement. Les champs qu'appelle le moteur de qualification s'y ajoutent.
> — C12 Registre, Bénin, § 1 « Socle retenu » (repris en E01 Bénin)

> Le socle de douze rubriques reprend le modèle de registre publié par l'Autorité de protection des données du Bénin, le plus détaillé des deux juridictions, sans retranchement. S'y ajoutent les mentions propres au Togo et les champs qu'appelle le moteur. Cette origine est documentée ici et ici seulement : les livrables de chaque juridiction ne citent que le droit qui leur est applicable, et la colonne juridiction dit, champ par champ, où il est servi.
> — Notice d'implémentation, § 6

> La liste exhaustive, avec type, valeurs, caractère obligatoire par juridiction et rattachement au moteur, figure dans le fichier registre-champs.csv du dossier commun. Elle compte 70 champs, dont 64 applicables à cette juridiction.
> — C12 Togo, § 3 (Bénin : « dont 66 applicables à cette juridiction »)

> registre-champs.csv | Commun, _spécifications développeur | 70 champs du registre, avec type, valeurs, juridiction, caractère obligatoire, rattachement au moteur et inclusion dans les exports
> — Notice d'implémentation, inventaire des fichiers

### Le registre publié, opposable

> La fiche intègre le registre opposable, alimente l'indice et devient exportable.
> — G04, § 4, étape 5 « Publiée au registre »

> […] Saisie libre, enregistrement automatique, aucun contrôle bloquant. La fiche n'apparaît pas au registre publié.
> — G04, § 4, étape 1 « Brouillon »

### Ses exports (le registre complet)

> PDF, une fiche par page, gabarit du livrable E01
> CSV et XLSX, une ligne par traitement, colonnes ci-dessous
> Export complet et structuré du dossier de conformité, pour la réversibilité (art. 41)
> — E02 Registre complet, § 1 « Formats d'export »

> Ordre des colonnes : identité de l'organisation, puis les champs du traitement dans l'ordre des blocs. Les tableaux imbriqués (accès, communications, transferts, sous-traitants, droits) sont exportés soit en colonnes concaténées, soit dans un onglet séparé lié par la référence de la fiche. L'onglet séparé est préféré.
> — E02, § 2

> Les champs portant export_registre=non ne figurent sur aucun export ni sur aucune fiche. Il en va ainsi de l'origine dans la cartographie AMELEGAL, identifiant de production conservé pour la seule traçabilité interne du référentiel.
> — E02, § 3

> Date d'édition, identité de l'auteur, mention du cabinet lorsque l'export est produit sous mandat, juridiction et version du référentiel appliquées. La production de l'export est consignée au journal de conformité.
> — E02, § 4 « Mentions de pied de document »

### Un cas à ne pas confondre

> **Registre destiné exclusivement à l'information du public** | Un registre qu'un texte destine à la consultation du public ou de toute personne justifiant d'un intérêt légitime, et qui n'a pas d'autre objet. | art. 5, 2°
> — D04 Togo. Ce n'est pas le registre de Waɖɛ : c'est une caractéristique d'un traitement, qui le dispense de formalité (bulle `registre_information_public` : « Ce caractère dispense le traitement de toute formalité préalable. »).

## 4. Les données de l'organisation

> **Données de conformité** | L'ensemble des informations saisies, importées ou produites dans l'espace de l'Organisation : fiches de traitement, qualifications, dossiers de formalité, analyses d'impact, incidents, tâches, journal, pièces jointes et documents générés.
> — H04, définitions

---

## Lecture d'ensemble

| Notion | Définition selon AMELEGAL | Source principale |
|---|---|---|
| **Traitement** | Une opération sur des données personnelles, ce qu'on fait des données (collecte, consultation, archivage…). Une fonction ou un service n'est pas un traitement. | D04, bulle `traitement`, cartographie v3 |
| **Fiche de traitement** (= fiche de registre) | Le document qui décrit **un** traitement ; « chaque traitement fait l'objet d'une fiche distincte au registre ». Son modèle de données est `registre-champs.csv`, son gabarit E01, son cycle de vie G03 et G04. | bulle `traitement`, Notice § 6, E01, G03, G04 |
| **Registre** (= registre des activités de traitement) | L'ensemble des fiches **publiées** d'une organisation : le « registre opposable ». Une fiche en Brouillon « n'apparaît pas au registre publié ». | C04, C12, G04 § 4, E02 |
| **Registre type** | Le registre produit par AMELEGAL (156 fiches au Togo, 139 au Bénin), d'où sont tirés les modèles sectoriels. | F02 |
| **Cartographie** | La nomenclature des traitements proposés par défaut, avec des codes stables. Elle ne contient pas encore les champs de la fiche. | Cartographie v3 |

Ce que les textes ne disent pas : aucun livrable ne donne une définition formelle et isolée de
« fiche » ni de « registre » dans le glossaire D04. Seul « traitement » y est défini. Les deux
autres notions se déduisent des passages cités ci-dessus.
