# Le recensement des traitements : citations exactes de la documentation AMELEGAL

Ce document rassemble, sans reformulation, ce que les livrables d'AMELEGAL disent du recensement
des traitements, c'est-à-dire de la façon dont les fiches de traitement naissent dans Waɖɛ.
Les citations sont classées par étape.

Chemins des sources :

- F01, F04 : `00 Commun aux deux pays/02 Livrables communs/F - Questionnaires et contenus métier/`
- F02 : `01 Togo/01 Livrables Togo/` et `02 Bénin/01 Livrables Bénin/`
- G03, G04 : `00 Commun aux deux pays/02 Livrables communs/G - Règles de gestion/`
- H01 : `00 Commun aux deux pays/02 Livrables communs/H - Contenus éditoriaux et juridiques/`
- Cartographie v3 : `00 Commun aux deux pays/00 Références du projet/Cartographie_traitements_donnees_personnelles_v3.docx`
- C12, E02 : dossiers des livrables de chaque pays ; Notice : `_spécifications développeur/`

> **Attention, deux sens du mot.** Dans C06, C08, D02, D04 et `registre-champs.csv`, « recensement »
> désigne le **recensement de la population**, une mission régalienne qui oriente la qualification
> (TG-Q7, BJ-Q5). Ce sens-là est traité en annexe, § 7.

---

## 1. Le principe : trois façons de recenser

> 2 | Recensez vos traitements | Par un diagnostic guidé d'une dizaine de minutes, par l'import de votre registre existant ou à partir de modèles sectoriels.
> — H01, étapes de la page d'accueil

> Waɖɛ recense vos traitements de données personnelles, détermine la formalité due à l'autorité de contrôle et vous accompagne jusqu'à sa décision. Conçu par les juristes d'AMELEGAL, appliqué au droit togolais et au droit béninois.
> — H01

> Depuis l'adoption des lois de protection des données à caractère personnel, les organisations publiques et privées de la sous-région doivent recenser leurs traitements, accomplir des formalités auprès de l'autorité de contrôle, sécuriser les données, répondre aux personnes concernées et réagir à la moindre violation.
> — H01

## 2. La nomenclature : la cartographie des traitements (v3)

> Document de travail interne. Il fixe la nomenclature des traitements proposés par défaut aux utilisateurs de Waɖɛ. Il ne comporte pas encore les champs de la fiche de registre (finalité détaillée, base légale, catégories de personnes et de données, destinataires, durées de conservation, transferts, mesures de sécurité, formalité préalable, nécessité d'une analyse d'impact), qui feront l'objet d'un lot distinct. Aucun intitulé ne vaut, en l'état, avis juridique sur la licéité du traitement correspondant.
> — Cartographie v3, avertissement

> Le présent document recense les traitements de données à caractère personnel susceptibles d'être mis en œuvre par les organisations établies au Togo et au Bénin. Il constitue le référentiel administrable à partir duquel Waɖɛ propose à l'utilisateur, en fonction de son secteur et de sa taille, la liste des traitements à inscrire dans son registre. […]
> — Cartographie v3, « Objet et méthode »

> Premièrement, une compétence, une fonction ou un service ne constitue pas un traitement. Seule est retenue l'opération qui met en œuvre des données relatives à une personne physique identifiée ou identifiable. […]
> — Cartographie v3, « Objet et méthode »

> Troisièmement, chaque rubrique reçoit un code stable destiné à l'ingestion dans le référentiel du moteur de qualification. Le code se lit ainsi : lettre de partie, code de rubrique, numéro d'ordre. Ainsi, G-RH-04 désigne le quatrième traitement de la rubrique administration du personnel et paie du socle générique, S-EME-01 le premier traitement de la rubrique monnaie électronique, et C-TG-COM-ETA-01 le premier traitement de la rubrique état civil des communes togolaises. Ces codes ne doivent plus être modifiés une fois le référentiel chargé.
> — Cartographie v3, « Objet et méthode »

> Le socle générique de la partie 1 s'applique à toute organisation. Les rubriques sectorielles de la partie 2 s'y ajoutent et ne s'y substituent pas. La partie 3 est réservée aux collectivités territoriales et distingue le Togo du Bénin, les deux États ne partageant ni la même organisation territoriale ni la même répartition des compétences.
> — Cartographie v3, « Objet et méthode »

> Les traitements ci-après se rencontrent dans toute organisation employant du personnel et entretenant une relation avec des tiers, quels que soient sa forme juridique et son secteur. Ils constituent le tronc commun du référentiel et doivent être proposés par défaut à tout utilisateur, avant application des filtres sectoriels de la partie 2.
> — Cartographie v3, Partie 1

### Le lien entre la fiche et la cartographie

> t.origine_cartographie | Traçabilité interne | Origine dans la cartographie AMELEGAL | texte | R
> — C12 (Togo et Bénin)

> export_registre | oui ou non. Un champ marqué non n'apparaît sur aucun export, aucune fiche imprimable et aucun dossier de formalité. Cas d'usage : l'origine dans la cartographie AMELEGAL, identifiant de production interne
> — Notice d'implémentation du référentiel

> Les champs portant export_registre=non ne figurent sur aucun export ni sur aucune fiche. Il en va ainsi de l'origine dans la cartographie AMELEGAL, identifiant de production conservé pour la seule traçabilité interne du référentiel.
> — E02 (Togo et Bénin)

## 3. Première voie : le diagnostic guidé d'amorçage (F01)

> Questionnaire proposé à l'étape 6 de l'onboarding, d'une durée d'environ dix minutes, destiné à faire naître les premières fiches de traitement sans exiger de l'utilisateur qu'il connaisse le vocabulaire juridique. Il ne produit jamais une fiche publiée : chaque fiche créée l'est au statut Brouillon.
> — F01, § 1 « Objet et durée »

> | N° | Question | Réponses | Effet |
> |---|---|---|---|
> | 1 | Quelle est l'activité principale de votre organisation ? | liste sectorielle | sélectionne le jeu de fiches types proposé |
> | 2 | Combien de personnes y travaillent ? | tranche | renseigne l'effectif et pondère le volume proposé |
> | 3 | Employez-vous du personnel salarié ? | oui, non | propose paie, dossier du personnel, recrutement |
> | 4 | Recrutez-vous, même occasionnellement ? | oui, non | propose recrutement et candidatures |
> | 5 | Tenez-vous un fichier de clients, d'usagers, de patients ou d'élèves ? | cases à cocher | propose la fiche correspondante et fixe les catégories de personnes |
> | 6 | Faites-vous de la prospection ou envoyez-vous des communications ? | oui, non | propose prospection et gestion des consentements |
> | 7 | Vos locaux sont-ils équipés de caméras ou d'un contrôle d'accès ? | cases à cocher | propose vidéosurveillance, contrôle d'accès |
> | 8 | Traitez-vous des informations de santé, judiciaires ou syndicales ? | cases à cocher, avec bulle | renseigne l'indicateur de données sensibles |
> | 9 | Utilisez-vous un identifiant national ou un dispositif biométrique ? | cases à cocher, avec bulle | renseigne les caractéristiques appelant l'autorisation |
> | 10 | Certaines de vos données sont-elles hébergées ou consultables depuis l'étranger ? | oui, non, je ne sais pas | renseigne le transfert international ; je ne sais pas ouvre une tâche |
> | 11 | Confiez-vous des traitements à des prestataires extérieurs ? | oui, non | renseigne la sous-traitance et ouvre la liste des prestataires |
> | 12 | Êtes-vous une administration, une collectivité ou chargé d'une mission de service public ? | oui, non, avec bulle | renseigne la qualité de l'organisme |
> | 13 | Une personne est-elle désignée, auprès de l'autorité, pour la protection des données ? | oui, non, je ne sais pas | renseigne l'indicateur juridique de désignation ; je ne sais pas vaut non |
>
> — F01, § 2 « Questions »

> Aucun champ juridique brut n'est présenté : les notions déterminantes sont posées en langage courant et accompagnées de leur bulle.
>
> Les questions 8, 9, 10, 12 et 13 alimentent directement le moteur. Une réponse "je ne sais pas" ne vaut jamais oui : elle vaut non et ouvre une tâche de vérification affectée au correspondant.
>
> Chaque fiche engendrée porte la mention de son origine et le taux de complétude atteint.
>
> Le diagnostic est interruptible et reprenable, la progression étant annoncée sous la forme Étape n sur 13.
>
> Le questionnaire est administrable depuis le back-office. Le tronc est commun aux juridictions ; les questions 8, 9 et 12 suivent le référentiel de la juridiction retenue.
> — F01, § 3 « Règles »

> À l'issue, Waɖɛ affiche le nombre de fiches créées, les champs manquants les plus fréquents et une seule action recommandée pour démarrer, conformément à l'étape 8 du parcours d'onboarding.
> — F01, § 4 « Sortie »

## 4. Deuxième voie : les modèles sectoriels (F02)

> Le registre type de la juridiction, produit par AMELEGAL et versé au dossier Sources et référentiels, compte 156 fiches. Il constitue la matière première des modèles sectoriels : chaque modèle est une fiche de ce registre, pré-remplie et rattachée à un secteur.
> — F02 Togo, § 1 « Source » (F02 Bénin : « compte 139 fiches »)

> | Modèle | Secteur | Champs pré-remplis | Champs laissés vides |
> |---|---|---|---|
> | Gestion de la paie | tous secteurs | finalité, catégories de données et de personnes, base juridique, durée, destinataires internes | volume, mesures de sécurité, outils |
> | Fichier de clients et de prospects | tous secteurs | finalité, catégories, base juridique, durée | volume, transferts, sous-traitants |
> | Vidéosurveillance | tous secteurs | finalité, catégories, durée, destinataires, mentions d'information | zones filmées, volume, mesures de sécurité |
> | Contrôle d'accès | tous secteurs | finalité, catégories, durée | technologie employée, présence de biométrie |
> | Dossier médical | santé | finalité, catégories, données sensibles, base juridique, durée | volume, destinataires, sous-traitants |
> | Dossier scolaire | éducation | finalité, catégories, base juridique, durée | volume, destinataires |
> | Gestion des bénéficiaires | ONG et bailleurs | finalité, catégories, base juridique, durée | volume, transferts |
> | Connaissance du client | finance inclusive et paiement | finalité, catégories, base juridique, durée, obligation légale invoquée | volume, sous-traitants |
>
> — F02, § 2 « Modèles à livrer au lot 1 » (identique au Togo et au Bénin)

> Un modèle ne préremplit jamais un champ déterminant pour le moteur : la qualification doit résulter des réponses propres au traitement.
>
> Un modèle est rattaché à une ou plusieurs juridictions. Son application à une organisation relevant d'une autre juridiction est signalée.
>
> Les durées de conservation préremplies sont des repères indicatifs modifiables, et sont présentées comme tels.
>
> Un modèle appliqué produit une fiche au statut Brouillon, jamais une fiche publiée.
> — F02, § 3 « Règles »

## 5. Troisième voie : l'import du registre existant

> […] par l'import de votre registre existant […]
> — H01 (seule mention dans toute la documentation ; voir « Ce que les textes ne disent pas »)

> Données de conformité | L'ensemble des informations saisies, importées ou produites dans l'espace de l'Organisation : fiches de traitement, qualifications, dossiers de formalité, analyses d'impact, incidents, tâches, journal, pièces jointes et documents générés.
> — H04, définitions

## 6. Outil complémentaire : les trames de collecte auprès des services métier (F04)

> Questionnaires imprimables destinés aux services métier qui détiennent l'information sur les traitements sans connaître le droit applicable. Ils sont engendrés depuis le mode tout expliquer, chaque question portant l'aide dépliée, et se remplissent hors ligne.
> — F04, § 1 « Objet »

> | Trame | Destinataire | Contenu |
> |---|---|---|
> | Recensement d'un traitement | tout service | Ce que vous faites, pourquoi, avec quelles informations, sur qui, qui y accède, combien de temps vous les gardez |
> | Ressources humaines | service du personnel | Recrutement, dossier individuel, paie, absences, discipline, formation, santé au travail |
> | Commercial et relation client | service commercial | Prospection, contrats, facturation, réclamations, fidélité, enquêtes de satisfaction |
> | Systèmes d'information | service informatique | Comptes et habilitations, journalisation, sauvegardes, prestataires, hébergement, localisation des données |
> | Sécurité et locaux | services généraux | Vidéosurveillance, contrôle d'accès, registre des visiteurs, alarme |
> | Prestataires | achats et juridique | Liste des prestataires ayant accès à des données, prestation confiée, contrat, pays d'exécution |
>
> — F04, § 2 « Trames à livrer »

> Une question par information attendue, formulée sans terme juridique, avec l'aide correspondante imprimée en regard.
>
> Chaque trame indique le champ de la fiche que la réponse alimente, afin que la saisie ultérieure soit mécanique.
>
> Les questions déterminantes pour le moteur sont signalées par un repère visuel et ne peuvent être laissées vides.
>
> Un encadré rappelle que la réponse engage le service qui la fournit et sera consignée au registre.
>
> Les trames sont administrables et rattachées à une juridiction, la terminologie suivant celle du référentiel.
> — F04, § 3 « Règles de rédaction »

## 7. Ce qui suit le recensement : la fiche au statut Brouillon

> Fiche de traitement | Brouillon, Soumise à qualification, Qualifiée, Visée, Publiée au registre, À réviser, Archivée
> — G03

> 1 | Brouillon | Contributeur métier ou consultant contributeur | Saisie libre, enregistrement automatique, aucun contrôle bloquant. La fiche n'apparaît pas au registre publié.
> 2 | Soumise à qualification | Contributeur | Contrôle de complétude des champs obligatoires, notification au correspondant, fiche non modifiable par le contributeur sauf renvoi.
> — G04, § 4 « Circuit de validation »

> Créer une fiche | Admin. organisation : X | Correspondant : X | Responsable de traitement : X | Contributeur métier : P | Lecteur-auditeur : -
> Modifier une fiche au statut Brouillon | X | X | X | P | -
> — G04, § 1 (« P permis dans le périmètre de services ou de directions affecté à l'utilisateur »)

## Annexe : l'autre sens, le recensement de la population

> TG-Q7 | Concerne-t-il la sûreté de l'État, la sécurité publique, la Défense nationale ou le recensement ? | OUI | SORTIE : TG-ACTE | art. 9, 1° et 3°
> TG-Q7 oui : Traitement opéré pour le compte d'une personne publique et portant sur une mission régalienne ou le recensement : il est décidé par acte réglementaire pris après avis motivé de l'IPDCP.
> — C06 Togo

> BJ-Q5 | Porte-t-il sur l'un des cinq objets de l'article 411 : […] recensement de la population ; […] ? | OUI | SORTIE : BJ-DECRET | art. 411
> — C06 Bénin

> Mission régalienne | Les activités que l'État n'exerce que par lui-même : sûreté de l'État, défense, sécurité publique, poursuite des infractions, recensement de la population.
> — D04 (Togo et Bénin) ; même définition dans D02 et `bulles-information.json`

> TG-AIPD-4 | Traitement intéressant la sûreté de l'État, la sécurité publique, la Défense nationale ou le recensement
> — C08 Togo (critère de déclenchement de l'analyse d'impact)

---

## Ce que les textes ne disent pas

1. **L'import du registre existant** n'est mentionné que par une phrase de H01. Aucun livrable ne
   précise le format accepté (tableur, CSV, modèle APDP), la correspondance des colonnes avec
   `registre-champs.csv`, ni le statut des fiches importées. Par analogie avec F01 et F02, ce
   statut serait Brouillon.
2. **La « liste sectorielle » de F01 (question 1)** n'est pas définie. Aucun texte ne dit si elle
   reprend les rubriques de la partie 2 de la cartographie (10 secteurs), les secteurs de F02
   (8 modèles), ou une autre liste.
3. **Le lien entre la cartographie, les modèles F02 et le registre type.**
   - La cartographie fixe des codes stables (G-RH-04…), mais « ne comporte pas encore les champs
     de la fiche ».
   - F02 tire ses modèles du registre type (156 fiches au Togo, 139 au Bénin), mais ne livre que
     8 modèles au lot 1.
   - Aucune table ne relie un code de la cartographie à un modèle F02 ou à une fiche du registre
     type.
4. **« Secteur et taille ».** La cartographie dit que les traitements sont proposés « en fonction
   de son secteur et de sa taille ». F01 dit que l'effectif « pondère le volume proposé », sans
   donner de règle de pondération.
5. **Les trames F04 et la saisie.** Les trames se remplissent hors ligne, et la « saisie
   ultérieure » est dite « mécanique ». Aucun texte ne dit si cette saisie se fait à la main ou par
   un import des trames remplies.
