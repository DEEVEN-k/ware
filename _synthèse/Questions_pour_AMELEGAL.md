# Waɖɛ : questions à poser à AMELEGAL

GENKIBO a relevé ces questions en lisant les livrables et en développant la modélisation et les
seeders. Chaque question cite la source qui la fait naître. Elle indique aussi, quand il y en a
une, l'hypothèse retenue en attendant la réponse.

**Priorité**
- **B** = bloque le développement d'une fonction.
- **I** = important : nous avançons sur une hypothèse qu'AMELEGAL doit confirmer.
- **F** = forme ou cohérence documentaire.

---

## A. Documents manquants

| N° | Prio. | Question | Source |
|---|---|---|---|
| A1 | B | Pouvez-vous verser au dépôt le **cahier des charges fonctionnel et technique** (v1.0 du 12 août 2026) ? Tous les livrables y renvoient (art. 7, 12, 14, 25.5, 26.2, 26.4, 41…), et nous ne l'avons pas. | tous les livrables, rubrique « Sources » |
| A2 | B | Pouvez-vous fournir **G06**, la grille tarifaire ? Les CGV H06 en dépendent : formules, prix, taxes, décompte des mandats. | H06, art. 2.2 et 4.3 (crochets [●]) |
| A3 | I | Pouvez-vous fournir les valeurs de **G07** dans un fichier lisible par la machine (JSON ou CSV), comme `alertes.json` ? Nous les avons recopiées à la main depuis le Word. | G07 ; notre fichier `parametres-g07.json` |
| A4 | I | La **loi béninoise n° 2020-35**, qui modifie la loi 2017-20 (passage à 8 membres à l'art. 464), manque au dépôt. Le texte fourni n'est pas consolidé. Pouvez-vous verser la version consolidée ? | Loi 2017-20, art. 464 |
| A5 | F | L'annexe de la cartographie v3 sur les compétences « hors traitement » est annoncée, mais le texte s'arrête sur un fragment tronqué. Pouvez-vous fournir la version complète ? | Cartographie v3 |
| A6 | F | Quand comptez-vous rédiger **D03** (fiches développées) et compléter **K01** et **K02**, qui sont encore « À renseigner » ? | D03, K01, K02 |

## B. Mandats (G05, G04, H04, H05)

| N° | Prio. | Question | Source | Hypothèse retenue en attendant |
|---|---|---|---|---|
| B1 | B | Qu'est-ce qui fait passer un mandat de **Accepté** à **Actif** ? Une date de début choisie par l'organisation, ou l'acceptation elle-même ? | G03 (statuts) ; G05 ne parle d'aucune date de début | Actif à la date de début, ou tout de suite s'il n'y en a pas. |
| B2 | B | H01 dit que l'organisation « l'accepte, **l'ajuste** ou la refuse ». Si l'organisation modifie le niveau, le périmètre ou la durée demandés, le cabinet doit-il **accepter à son tour** les nouveaux termes ? | H01 § 4.2 | Aucune contre-acceptation : le mandat ajusté devient actif. |
| B3 | B | Où et par qui se règle la possibilité d'« **interdire toute demande non sollicitée** » ? Aucun paramètre G07 ni aucune ligne de G04 ne la prévoit. | H05 art. 3.1 | Un réglage de l'organisation, modifiable par l'administrateur. |
| B4 | I | Une demande de mandat restée sans réponse **expire-t-elle** ? Faut-il une alerte pour signaler à l'organisation qu'une demande attend ? | G02 (aucune alerte), G03 | Pas d'expiration, mais une notification à l'organisation. |
| B5 | I | Le cabinet peut-il **retirer** sa demande avant la décision ? Peut-il **redemander** après un refus, et dans quel délai ? | G05, H05 | Retrait possible ; nouvelle demande permise. |
| B6 | I | Un cabinet peut-il détenir **plusieurs mandats simultanés** sur la même organisation, par exemple sur des périmètres différents ? | G05 § 1 | Un seul mandat actif par couple cabinet–organisation. |
| B7 | I | « Administrateur **authentifié** » : faut-il une double authentification pour accepter un mandat, ou la connexion ordinaire suffit-elle ? | G05 § 2, H04 art. 9.1, H05 art. 3.1 | Double authentification exigée. C'est plus strict que le texte. |
| B8 | I | Quand l'organisation **modifie** un mandat en cours (G04 : « modifier »), le changement s'applique-t-il immédiatement ? Le cabinet en est-il notifié ? | G04 § 1, H04 art. 9.4 | Effet immédiat et notification au cabinet. |
| B9 | I | Dans quel délai et selon quelle forme l'organisation peut-elle **s'opposer à l'affectation d'un consultant** ? Que devient l'accès du consultant pendant ce temps ? | G04, H04 art. 9.3, H05 art. 3.3 | Opposition à tout moment, avec retrait immédiat de l'accès. |
| B10 | F | La révocation figure parmi les actions « réservables ». Faut-il comprendre que l'organisation peut **interdire au cabinet de révoquer** ? Or seul l'administrateur de l'organisation peut révoquer (G04). | G05 § 3, G04 § 1 | Cette réserve vise un consultant en pilotage complet qui agirait pour l'organisation. |

## C. Recensement des traitements (F01, F02, F04, cartographie, H01)

| N° | Prio. | Question | Source | Hypothèse retenue en attendant |
|---|---|---|---|---|
| C1 | B | **Import du registre existant** : quels formats accepter (XLSX, CSV, modèle APDP) ? Avec quelle correspondance des colonnes vers `registre-champs.csv` ? Avec quel statut pour les fiches importées ? Seule une phrase de H01 en parle. | H01 | Import XLSX ou CSV selon un gabarit Waɖɛ ; fiches importées en Brouillon. |
| C2 | B | Quelle est la **« liste sectorielle »** de la question 1 de F01 : les 10 secteurs de la partie 2 de la cartographie, les secteurs des modèles F02, ou une autre liste ? | F01 Q1 | Les rubriques de la partie 2 de la cartographie. |
| C3 | B | Pouvez-vous fournir la **table de correspondance** entre les codes de la cartographie (G-RH-04…), les fiches du registre type et les modèles F02 ? Sans elle, F01 ne peut pas proposer les bonnes fiches. | Cartographie v3, F02 § 1 | Aucune pour l'instant. |
| C4 | B | Quel est le **registre type qui fait foi** ? F02 annonce 156 fiches (Togo) et 139 (Bénin). Le *Registre_type* commun en compte 142 (v3.0), le *Registre_original* 164 (v4.0). | F02 § 1, Références du projet | À trancher. |
| C5 | I | **« Secteur et taille »** : quelle est la règle par laquelle l'effectif « pondère le volume proposé » ? | Cartographie v3, F01 Q2 | L'effectif ne retire aucune fiche : il ne sert qu'à préremplir `t.volume_personnes`. |
| C6 | I | Les **trames F04** remplies hors ligne sont-elles ressaisies à la main, ou faut-il prévoir leur import ? | F04 § 3 (« saisie ultérieure mécanique ») | Ressaisie manuelle guidée, champ par champ. |
| C7 | I | La cartographie « ne comporte pas encore les champs de la fiche de registre », qui « feront l'objet d'un lot distinct ». Quand ce lot sera-t-il livré ? | Cartographie v3, avertissement | Nous proposons les intitulés seuls. |
| C8 | F | F02 ne livre que **8 modèles au lot 1**. Combien de modèles, et lesquels, sont prévus aux lots suivants ? | F02 § 2 | — |

## D. Fiche de traitement et registre (C12, E01, E02, G03, G04)

| N° | Prio. | Question | Source | Hypothèse retenue en attendant |
|---|---|---|---|---|
| D1 | B | Qu'est-ce qu'une **« modification substantielle »** d'une fiche publiée, celle qui la fait passer À réviser et peut ouvrir une nouvelle déclaration ? Quels champs la déclenchent ? | G03 | Toute modification d'un champ qui alimente le moteur (`alimente_moteur = oui`). |
| D2 | B | G03 donne les **statuts** sans les **transitions**. Pouvez-vous valider les transitions que nous avons déduites de G04 ? | G03, G04 § 4 | Voir `_modélisation/03-diagrammes-etats.md`. |
| D3 | I | Quel est le **format de la référence d'une fiche**, citée en en-tête de E01 et dans l'onglet séparé de E02 ? | E01 en-tête, E02 § 2 | Un préfixe par organisation suivi d'un numéro séquentiel. |
| D4 | I | `t.juridiction` : « un traitement peut relever de plusieurs juridictions », mais le champ est de type `liste` et non `liste multiple`. Lequel est juste ? | registre-champs.csv | Liste multiple, avec une qualification par juridiction. |
| D5 | I | `t.volume_personnes` est une **tranche**, alors que le seuil d'AIPD est un **nombre** (10 000). Comment les comparer ? | CSV, référentiels | Critère réuni si la borne basse de la tranche atteint le seuil. |
| D6 | F | Dans E01, certaines lignes du corps de la fiche n'ont pas de **libellé** (« 2. 1 », « 7. 4 »…). Pouvez-vous les compléter ? | E01 § 3 (Togo et Bénin) | — |

## E. Référentiels machine, champs et bulles

| N° | Prio. | Question | Source | Hypothèse retenue en attendant |
|---|---|---|---|---|
| E1 | B | Les questions des référentiels citent leurs champs en `bloc1.x`, `bloc2.x`, `bloc3.x`, alors que le CSV utilise `org.x` et `t.x`. Pouvez-vous **aligner les référentiels sur les identifiants du CSV**, ou fournir la table de correspondance ? | référentiels JSON, CSV | Table de correspondance chargée avec le référentiel. Les seeders signalent l'écart. |
| E2 | B | `bloc1.personne_publique_ou_mission_service_public` (TG-Q6, BJ-Q4, BJ-Q8) n'existe pas dans le CSV. Confirmez-vous qu'il vaut `org.nature_publique OU org.mission_service_public` ? | référentiels JSON | Champ calculé ainsi. |
| E3 | B | Les bulles **`categorie_donnees`** et **`droits_personnes`** sont citées dans le CSV (colonne `aide_id`), mais n'existent pas dans `bulles-information.json`. Pouvez-vous les rédiger ? | CSV, bulles JSON | Aucune bulle affichée (avertissement des seeders). |
| E4 | I | Le critère `BJ-AIPD-1` repose sur `aipd.score_risque`, produit par l'AIPD elle-même : le raisonnement est circulaire au moment de la qualification. Faut-il l'évaluer **après** l'AIPD (consultation préalable, art. 429) ? | referentiel-benin.json | Évalué après l'AIPD. |
| E5 | I | La notice annonce **11 types de champ**, le CSV en utilise **12** (`fichiers` en plus). Faut-il compléter la notice ? | Notice, CSV | Les 12 types sont acceptés. |
| E6 | F | `org.nature_publique` renvoie à la bulle `mission_service_public`. Est-ce voulu, ou faut-il une bulle propre ? | CSV | Voulu. |
| E7 | I | Togo : les **coordonnées de l'IPDCP** figurent dans C03, mais sont à `null` dans `referentiel-togo.json`. Bénin : celles de l'APDP restent à renseigner. Pouvez-vous compléter les deux référentiels ? | C03, référentiels JSON | — |

## F. Contradictions de fond à arbitrer

| N° | Prio. | Question | Source |
|---|---|---|---|
| F1 | B | Bulle « données sensibles » (Togo) : elle dit que leur présence écarte la déclaration, alors que CAS-TG-07 aboutit à une déclaration. **Laquelle fait foi ?** | D02 Togo, I01 CAS-TG-07 |
| F2 | B | Bulle « instruction » (Togo) : elle dit que le silence de l'IPDCP ne vaut pas acceptation, alors que l'art. 11 de la loi 2019-014 dit qu'il vaut avis favorable. Faut-il corriger la bulle ? | D02 Togo, loi art. 11 |
| F3 | B | Bulle « cadre domestique » (Togo) : elle dit que la loi ne prévoit pas d'exclusion domestique, alors que l'art. 3, 1° la prévoit. Faut-il corriger la bulle ? | D02 Togo, loi art. 3 |
| F4 | B | Logigramme C06 Togo : faut-il ajouter les cas de l'**art. 9, 2°, 4° et 5°** ? Faut-il examiner l'**art. 8** même quand la réponse à TG-Q5 (données sensibles) est « non », la loi ne posant pas cette condition ? | C06 Togo |
| F5 | I | Le libellé de **TG-Q8** ne cite pas deux de ses sept options. Faut-il le compléter ? | C06 Togo, referentiel-togo.json |
| F6 | B | **CAS-BJ-06** attend BJ-EXEMPTION avec BJ-Q4 = oui (personne publique), ce que la condition bloquante de BJ-Q8 interdit. Faut-il corriger le cas ou la condition ? | I01 Bénin, referentiel-benin.json |
| F7 | I | Bénin : D01 rend la notion « registre destiné à l'information du public » **déterminante**, alors que la bulle D02 la dit non retenue en droit béninois. Laquelle fait foi ? | D01 et D02 Bénin |
| F8 | F | D01 Bénin cite `t.caracteristiques_article_8`, un champ propre au Togo. S'agit-il d'une erreur de copie ? | D01 Bénin |
| F9 | I | Le **formulaire unique** de l'APDP propose la base « intérêt légitime », que l'art. 389 ne prévoit pas. Faut-il la proposer dans Waɖɛ pour le Bénin ? | Formulaire unique, loi 2017-20 art. 389 |

## G. Indice, alertes, statuts

| N° | Prio. | Question | Source | Hypothèse retenue en attendant |
|---|---|---|---|---|
| G1 | I | L'indice (G01) compte les formalités au statut « Récépissé reçu » ou « Dispense documentée ». Ces statuts n'existent pas dans le cycle du dossier (G03). Quelle correspondance retenir ? | G01, G03 | « Récépissé reçu » correspond à Acceptée. « Dispense documentée » correspond à une fiche publiée dont le régime n'est pas une formalité. |
| G2 | I | G07 et le référentiel donnent tous deux le seuil d'AIPD et les rappels de violation. **Lequel fait foi** en cas d'écart ? | G07, référentiels JSON | Le référentiel fait foi, et l'écart est signalé. |

## H. Documents juridiques et éditoriaux

| N° | Prio. | Question | Source |
|---|---|---|---|
| H1 | I | Pouvez-vous compléter les **champs [●]** de H02, H03, H04 et H06 (RCCM, NIF, hébergeur, durées de conservation, modalités de décompte) ? | H02, H03, H04, H06 |
| H2 | I | H04 cite la loi togolaise n° 2017-07, art. 40, en la signalant comme non vérifiée. Pouvez-vous confirmer cette référence ? | H04 |
| H3 | F | Les PDF des registres affichent « Warê » au lieu de « Waɖɛ » et coupent des lignes. Les PDF des registres types Togo et Bénin sont plus anciens que les xlsx. Pouvez-vous les régénérer ? | Registres PDF |
| H4 | F | Bénin : *labellisation_c2.pdf* est en réalité la décision 2025-005 et *certification_c2.pdf* la décision 2025-004. La liste des pièces à joindre inverse les annexes 3 et 4. Pouvez-vous corriger les noms et la liste ? | Sources Bénin |
| H5 | F | Plusieurs livrables ont des défauts de forme : numérotation sautée dans C08 et E03, sections absentes dans C02, C10 et C11 (Bénin). Pouvez-vous les corriger ? | C02, C08, C10, C11, E03 |
