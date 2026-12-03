# Le mandat : citations exactes de la documentation AMELEGAL

Ce document rassemble, sans reformulation, tout ce que les livrables d'AMELEGAL disent du mandat.
Les citations sont classées selon les étapes du parcours. Chaque citation porte sa source et son article.
Les textes ont été extraits des fichiers `.docx` et `.json` du dépôt.

Chemins des sources :

- G02, G03, G04, G05, G07 : `00 Commun aux deux pays/02 Livrables communs/G - Règles de gestion/`
- H01, H03, H04, H05, H06 : `00 Commun aux deux pays/02 Livrables communs/H - Contenus éditoriaux et juridiques/`
- I02 : `00 Commun aux deux pays/02 Livrables communs/I - Recette et validation/`
- `alertes.json`, `bulles-information.json` : `00 Commun aux deux pays/02 Livrables communs/_spécifications développeur/`

---

## 0. Définition

> **Mandat** | L'acte par lequel l'Organisation autorise un Cabinet à accéder à ses Données de conformité et à agir en son nom dans le Service, dans les limites qu'elle fixe.
> — H04, définitions

> L'acte par lequel une organisation autorise un cabinet à accéder à ses données de conformité et à agir en son nom dans Waɖɛ. Il est exprès, révocable à tout moment et traçable.
> — `bulles-information.json`, bulle `mandat`, « definition »

> Le mandat est le seul fondement d'un accès entre organisations. Il n'a aucun effet sur la qualification des traitements.
> — `bulles-information.json`, bulle `mandat`, « consequence »

> On entend en outre par « Consultant » tout utilisateur rattaché au compte du Cabinet et par « Organisation mandante » toute organisation ayant consenti un Mandat au Cabinet.
> — H05, art. 1.2

## 1. La demande

> Le Cabinet n'accède aux données d'une organisation qu'en vertu d'un Mandat exprès, consenti par un administrateur authentifié de celle-ci. Le Cabinet peut adresser une demande de Mandat, en indiquant le niveau, le périmètre et la durée souhaités, ou inviter l'organisation à créer son compte. Aucun accès n'est ouvert avant acceptation. L'organisation peut refuser sans motif et peut interdire toute demande non sollicitée.
> — H05, art. 3.1

> Dans Waɖɛ, un cabinet n'accède jamais aux données d'une organisation de sa propre initiative. Vous adressez une demande de mandat ; l'organisation l'accepte, l'ajuste ou la refuse, et fixe le niveau, le périmètre et la durée de votre intervention. Vous affectez ensuite nominativement les consultants habilités. Toute action accomplie sous mandat est tracée au journal de l'organisation, avec l'identité de l'intervenant et celle de votre cabinet. Cette rigueur protège vos clients ; elle protège aussi votre responsabilité professionnelle.
> — H01, § 4.2 « Un accès fondé sur le mandat » (page cabinets)

## 2. La décision de l'organisation

> Le mandat est consenti par l'organisation cliente, et par elle seule. Aucun rôle de cabinet, aucun rôle du back-office ne permet de s'octroyer, d'étendre ou de prolonger un mandat.
> — G05, § 2

> Le mandat est exprès : une demande ne produit effet qu'après acceptation par un administrateur de l'organisation, authentifié.
> — G05, § 2

> 9.1 L'Organisation peut consentir à un Cabinet un Mandat lui permettant d'accéder à ses Données de conformité et d'agir en son nom dans le Service. Le Mandat est consenti par l'Organisation et par elle seule, par l'intermédiaire d'un Administrateur authentifié. Aucun Cabinet, ni AMELEGAL, ne peut s'octroyer, étendre ou prolonger un Mandat.
> — H04, art. 9.1

> Le Cabinet ne peut s'octroyer, étendre ou prolonger un Mandat. Ces actes relèvent exclusivement de l'Organisation mandante, qui peut également modifier, suspendre ou révoquer le Mandat à tout moment, avec effet immédiat.
> — H05, art. 3.2

> Octroyer, modifier, suspendre ou révoquer un mandat | Admin. organisation : X | Correspondant : - | Responsable de traitement : - | Contributeur métier : - | Lecteur-auditeur : -
> — G04, § 1, matrice des rôles de l'organisation (« X permis, […] tiret interdit »)

> **Administrateur** | L'utilisateur de l'Organisation investi du rôle d'administrateur, habilité à gérer les comptes, les rôles, les mandats et l'abonnement.
> — H04, définitions

> Crée les comptes, attribue les rôles, consent et révoque les mandats, gère l'abonnement.
> — H01, description du rôle Administrateur

## 3. La portée fixée par l'organisation

> | Dimension | Valeurs | Effet |
> |---|---|---|
> | Niveau | Consultation, Contribution, Pilotage complet | Consultation : lecture et export seuls. Contribution : création et modification de fiches, sans validation ni dépôt. Pilotage complet : prérogatives du correspondant, y compris qualification, validation, formalités, analyses d'impact et violations. |
> | Périmètre | Toute l'organisation, certains services ou directions, certaines entités du groupe | Restreint les objets accessibles. Un mandat limité aux ressources humaines ne donne aucun accès aux traitements commerciaux. |
> | Durée | Indéterminée, à terme fixe | Un mandat à terme fixe expire automatiquement. Waɖɛ alerte les deux parties trente jours puis sept jours avant l'échéance. |
>
> — G05, § 1 « Trois dimensions de la portée »

> 9.2 L'Organisation fixe la portée du Mandat : son niveau (consultation, contribution ou pilotage complet), son périmètre (toute l'Organisation, certains services ou directions, certaines entités) et sa durée (indéterminée ou à terme fixe). Elle peut réserver à son équipe interne certaines actions, notamment le visa préalable au dépôt et la notification d'une violation à l'autorité.
> — H04, art. 9.2

> L'étendue des données sur lesquelles le cabinet peut intervenir : toute l'organisation, certains services, ou certaines entités du groupe.
> — `bulles-information.json`, bulle `perimetre_mandat`, « definition »

> Le périmètre ne se confond pas avec le niveau du mandat, qui détermine ce que le cabinet peut faire et non sur quoi.
> — `bulles-information.json`, bulle `perimetre_mandat`, « contre_exemple »

### Actions réservables

> L'organisation peut réserver certaines actions à son équipe interne, même sous mandat de pilotage complet. Sont réservables par défaut : le visa préalable au dépôt, la notification d'une violation à l'autorité, et la révocation d'un mandat.
> — G05, § 3

> Actions réservables par l'organisation même sous mandat de pilotage complet : le visa préalable au dépôt, la notification d'une violation à l'autorité, et la révocation d'un mandat.
> — G04, § 3

## 4. L'affectation des consultants

> 9.3 L'affectation nominative des consultants par le Cabinet est visible de l'Organisation, qui peut s'y opposer. Un consultant n'accède à l'Organisation qu'à la double condition d'un Mandat actif et d'une affectation nominative.
> — H04, art. 9.3

> Un Consultant n'accède à une Organisation mandante qu'à la double condition d'un Mandat actif et d'une affectation nominative par l'administrateur du Cabinet. L'affectation est visible de l'Organisation mandante, qui peut s'y opposer.
> — H05, art. 3.3

> S'opposer à l'affectation d'un consultant | Admin. organisation : X | autres rôles : -
> — G04, § 1, matrice des rôles de l'organisation

> | Rôle de cabinet | Portée dans le cabinet | Portée chez une organisation mandante |
> |---|---|---|
> | Administrateur de cabinet | Gère l'équipe, les affectations nominatives, la bibliothèque de modèles, la facturation et le paramètre d'accès au dossier propre du cabinet. Accède au dossier propre en toute hypothèse. | prérogatives du Correspondant, dans la limite du mandat |
> | Consultant référent | Pilote un portefeuille d'organisations auxquelles il est nominativement affecté. | prérogatives du Correspondant, dans la limite du mandat |
> | Consultant contributeur | Saisit et modifie, sans qualifier, valider ni déposer. | prérogatives du Contributeur métier, dans la limite du mandat |
> | Consultant lecteur | Lit et exporte. | prérogatives du Lecteur-auditeur, dans la limite du mandat |
>
> — G04, § 2 « Rôles au sein d'un cabinet »

## 5. L'accès d'un consultant

> Un consultant n'accède à une organisation qu'à la double condition d'un mandat actif et d'une affectation nominative, vérifiées côté serveur à chaque requête.
> — G05, § 2

> Le niveau de mandat plafonne les droits du consultant : le plus restrictif du rôle de cabinet et du niveau de mandat l'emporte toujours.
> — G05, § 2

> Le rôle de cabinet régit ce qu'un consultant peut faire ; le mandat consenti par l'organisation régit ce sur quoi il peut le faire. Les deux se combinent et le plus restrictif l'emporte toujours. Un consultant n'accède à une organisation qu'à la double condition d'un mandat actif et d'une affectation nominative.
> — G04, § 2

> Les droits d'un Consultant sont plafonnés par le niveau du Mandat : le plus restrictif du rôle de cabinet et du niveau de Mandat l'emporte toujours. Un consultant référent intervenant sous Mandat de contribution ne peut ni valider ni déposer.
> — H05, art. 3.4

> | Niveau de mandat | Plafond appliqué au consultant |
> |---|---|
> | Consultation | Lecture et export seuls, quelles que soient les prérogatives de son rôle de cabinet |
> | Contribution | Création et modification de fiches, sans qualifier, viser, publier ni déposer |
> | Pilotage complet | Prérogatives du Correspondant, sous réserve des actions que l'organisation s'est réservées |
>
> — G04, § 3 « Plafonnement par le niveau de mandat »

> Même exécution pour un consultant de cabinet, en croisant les quatre rôles de cabinet et les trois niveaux de mandat.
> — G04, recette

## 6. La traçabilité

> Toute action accomplie sous mandat est consignée au journal de conformité de l'organisation avec l'identité de la personne physique intervenante, celle du cabinet et la référence du mandat en vigueur au moment de l'action. Cette mention subsiste après la fin du mandat.
> — G05, § 4

> Chaque changement de statut est horodaté, attribué à son auteur et, le cas échéant, à son cabinet de rattachement, et consigné au journal de conformité.
> — G03

> 9.6 Toute action accomplie sous Mandat est consignée au journal de conformité de l'Organisation avec l'identité de l'intervenant, celle du Cabinet et la référence du Mandat. L'Organisation dispose d'une vue retraçant l'activité du Cabinet sur son dossier.
> — H04, art. 9.6

> 5.1 Toute action accomplie sous Mandat est consignée au journal de conformité de l'Organisation mandante avec l'identité du Consultant, celle du Cabinet et la référence du Mandat. Cette mention subsiste après la fin du Mandat.
> 5.2 L'Organisation mandante dispose d'une vue retraçant l'activité du Cabinet sur son dossier, exportable. Tout document produit sous Mandat porte de manière apparente la mention du Cabinet.
> — H05, art. 5.1 et 5.2

## 7. Les statuts

> Mandat | Demandé, Accepté, Refusé, Actif, Suspendu, Révoqué, Expiré
> — G03, tableau des cycles de vie

## 8. Suspension, modification, révocation, expiration

> Le mandat est révocable à tout moment, sans préavis ni motif, avec effet immédiat sur les accès, sessions ouvertes comprises.
> — G05, § 2

> La suspension interrompt les accès sans mettre fin au mandat ; elle se lève par la seule décision de l'organisation.
> — G05, § 2

> 9.4 L'Organisation peut modifier, suspendre ou révoquer le Mandat à tout moment, sans préavis ni motif. La révocation ou l'expiration emporte la fermeture immédiate des accès du Cabinet, sessions ouvertes comprises.
> — H04, art. 9.4

> 9.1 La révocation, l'expiration ou la suspension d'un Mandat entraîne la perte immédiate de tout accès du Cabinet aux données de l'Organisation mandante, sessions ouvertes comprises. Le Service alerte le Cabinet et l'Organisation trente puis sept jours avant le terme d'un Mandat à durée déterminée.
> — H05, art. 9.1 « Fin du Mandat et réversibilité »

> La décision par laquelle l'organisation met fin au mandat, sans préavis et sans motif. Elle produit effet immédiatement, y compris sur les sessions ouvertes.
> — `bulles-information.json`, bulle `revocation_mandat`, « definition »

> La suspension n'est pas la révocation : elle interrompt les accès sans mettre fin au mandat.
> — `bulles-information.json`, bulle `revocation_mandat`, « contre_exemple »

### Alerte d'échéance

> AL-10 | Mandat à échéance | un mandat à terme fixe approche de son terme | 30 jours avant le terme, puis 7 jours | au terme | application et courriel | 4
> AL-10 | Le mandat sur {organisation} expire le {date}. | non
> — G02 (repris dans `alertes.json` : « objet » : « Mandat à échéance », « fait_generateur » : « un mandat à terme fixe approche de son terme », « libelle » : « Le mandat sur {organisation} expire le {date}. »)

> Préavis d'échéance de mandat | 30 jours puis 7 jours | global | back-office
> — G07

> Dans la vue portefeuille d'un cabinet, chaque alerte porte le nom de l'organisation concernée et la bascule est automatique.
> — G02

## 9. Après la fin du mandat : données et réversibilité

> Le mandat n'emporte aucun transfert de propriété des données, ni désignation en qualité de correspondant.
> — G05, § 2

> 9.5 Le Mandat n'emporte aucun transfert de propriété des Données de conformité, y compris de celles saisies par le Cabinet, ni désignation du Cabinet en qualité de correspondant au sens de la loi.
> — H04, art. 9.5

> 10.1 Les Données de conformité appartiennent à l'Organisation, y compris celles saisies par un Cabinet sous Mandat.
> — H04, art. 10.1

> 9.2 L'Organisation mandante conserve l'intégralité des données produites sous Mandat, y compris celles saisies par le Cabinet : fiches, qualifications, dossiers, analyses d'impact, documents et pièces jointes.
> — H05, art. 9.2

> la réversibilité au profit de l'organisation à la fin du mandat, le cabinet ne conservant que l'historique de ses interventions, sans le contenu des fiches (article 9) ;
> — H05, note de présentation

> L'organisation conserve l'intégralité des données produites sous mandat ; le cabinet ne conserve que l'historique de ses interventions.
> — `bulles-information.json`, bulle `revocation_mandat`, « consequence »

> Historique d'intervention conservé par un cabinet après la fin d'un mandat | 5 ans à compter de la fin du mandat
> — H03, tableau des durées de conservation

> 7.3 Le Cabinet ne peut utiliser les exports réalisés sous Mandat qu'aux fins de sa mission et pour la durée de celle-ci.
> — H05, art. 7.3

> 8.2 La bibliothèque appartient au Cabinet et demeure dans son espace à l'issue de tout Mandat. […]
> — H05, art. 8.2

## 10. Mandat et désignation du correspondant

> 3.5 Le Mandat ne vaut pas désignation du Cabinet en qualité de correspondant au sens de la loi. Cette désignation, lorsqu'elle existe, est renseignée par l'Organisation mandante.
> — H05, art. 3.5

> L'existence d'un mandat confié à un cabinet ne vaut jamais désignation : ce sont deux actes distincts, aux effets distincts.
> — `bulles-information.json`, bulle `correspondant_role_applicatif`, « contre_exemple »

> L'existence d'un mandat de cabinet ou le port du rôle applicatif Correspondant n'emporte par lui-même aucune dispense. […]
> — `referentiel-togo.json`, « regle_moteur »

> T4 | Mandat de cabinet actif sans désignation renseignée | Aucune dispense, la qualification est inchangée
> — I02

## 11. Qualité du cabinet, dossier propre, facturation

> 6.1 Pour les données auxquelles il accède sous Mandat, le Cabinet agit pour le compte de l'Organisation mandante, en qualité de sous-traitant, sauf stipulation contraire de leur contrat. Il ne les traite que sur les instructions de celle-ci.
> — H05, art. 6.1

> 10.1 Le Cabinet dispose, dès la création de son compte, de son propre dossier de conformité, doté des mêmes modules que celui d'une organisation. Ce dossier n'est régi par aucun Mandat ; […]
> 10.3 […] Il est compris dans l'abonnement du Cabinet et n'est pas décompté comme un Mandat.
> — H05, art. 10.1 et 10.3

> L'abonnement du Cabinet est distinct de celui des Organisations mandantes. Ses modalités, notamment son éventuelle indexation sur le nombre d'organisations sous Mandat actif, sont fixées par les conditions générales de vente et le bon de commande. Le Service restitue au Cabinet le décompte des Mandats actifs sur lequel repose sa facturation.
> — H05

> 4.3 Pour l'abonnement Cabinet indexé sur le nombre de mandats actifs, le décompte est arrêté [● à la date de facturation ou selon la moyenne de la période] ; l'ajout de mandats en cours de période donne lieu à [● facturation au prorata ou régularisation à l'échéance].
> — H06, art. 4.3 (crochets ● laissés ouverts par AMELEGAL)

---

## Ce que les textes ne disent pas

Points absents de toute la documentation :

1. **Le passage d'Accepté à Actif.** G03 distingue les deux statuts, mais aucun texte ne dit ce qui fait passer de l'un à l'autre. Il n'est question nulle part d'une date de début.
2. **Le sens de « l'ajuste ».** H01 dit que l'organisation peut ajuster la demande. Aucun texte ne précise si le cabinet doit ensuite approuver les termes ajustés.
3. **Une demande sans réponse.** Aucun délai ne fait expirer une demande qui attend, et aucune alerte ne la signale.
4. **Ce qu'on peut faire de la demande avant la décision.** Aucun texte ne dit si le cabinet peut annuler une demande en attente, ni s'il peut redemander après un refus.
5. **« Authentifié ».** G05, H04 et H05 disent seulement « authentifié ». Ils ne parlent pas de double authentification.
6. **« Interdire toute demande non sollicitée ».** H05, art. 3.1 annonce cette possibilité, mais aucun paramètre G07 ni aucune ligne de G04 ne la porte.
