# Modèle de Données (MDD) - Church Manager API

Ce document présente le Modèle de Données déduit du contexte de persistance d'Entity Framework Core (`ChurchManagerContext`). Le système repose sur une architecture modulaire gérant les identités, la structure interne de l'église, les événements, la sécurité (RBAC) et les référentiels.

---

## 1. Module : Cœur & Identités (Gestion de l'héritage)

Le modèle utilise une stratégie d'héritage de type **TPT (Table-Per-Type)** ou une décomposition explicite 1:1 pour séparer les caractéristiques des individus (personnes physiques) et des structures partenaires (personnes morales) à partir d'une base commune.

### `personne` (Table de base)
Contient les informations communes à toutes les entités juridiques ou physiques enregistrées dans le système.

* `personneId` (**INT**, PK, Auto-incrément) : Identifiant unique de la personne.
* `identifiant` (**VARCHAR(50)**, Requis, Par défaut : `'0'`) : Identifiant fonctionnel ou technique secondaire.
* `nomcourant` (**VARCHAR(254)**, Indexé) : Nom d'usage ou dénomination rapide.
* `image` (**VARCHAR(254)**) : Chemin ou URL de l'image associée.
* `photo` (**BLOB / VARBINARY**) : Stockage binaire direct de la photo.
* `typepersonneId` (**INT**, FK → `typepersonne`) : Liaison vers la typologie de personne.
* `secteuractiviteId` (**INT**, Indexé) : Référence au secteur d'activité.
* `datecreated` (**DATETIME**) : Date de création de l'enregistrement.
* `datemodified` (**DATETIME**) : Date de dernière modification.
* `userId` (**INT**) : Identifiant de l'utilisateur ayant créé l'enregistrement.
* `userIdmodified` (**INT**) : Identifiant de l'utilisateur ayant modifié l'enregistrement.
* `isdeleted` (**INT**, Par défaut : `0`) : Indicateur pour le soft-delete (suppression logique).

### `personnephysique` (Spécialisation 1:1)
Contient les données civiles propres aux individus (membres, fidèles, visiteurs).

* `personneId` (**INT**, PK, FK → `personne`) : Identifiant unique (partagé avec la table de base).
* `nom` (**VARCHAR(254)**) : Nom de famille.
* `prenom` (**VARCHAR(254)**) : Prénoms.
* `nomjeunefille` (**VARCHAR(254)**) : Nom de jeune fille le cas échéant.
* `sexeId` (**INT**) : Identifiant du sexe/genre.
* `datenaissance` (**DATE**) : Date de naissance.
* `lieunaissance` (**VARCHAR(254)**) : Description textuelle du lieu de naissance.
* `lieunaissanceId` (**INT**, Indexé) : Référence géographique du lieu de naissance.
* `nationaliteId` (**INT**, FK → `pays`) : Pays de nationalité.
* `groupesanguinId` (**INT**, FK → `groupesanguin`) : Groupe sanguin de l'individu.
* `religionId` (**INT**, FK → `religion`) : Religion d'origine ou d'appartenance.
* `professionId` (**INT**, FK → `profession`) : Métier/Profession exercée.
* `situationmatrimonialeId` (**INT**, FK → `situationmatrimoniale`) : Statut marital.
* `fonctionId` (**INT**, Indexé) : Fonction occupée dans la société ou l'église.
* `principalId` (**INT**, Indexé) : Référence interne (possible lien utilisateur).
* `gaucher` (**TINYINT**, Par défaut : `0`) : Indicateur (0 = Droitier, 1 = Gaucher).
* `handicap` (**TINYINT**, Par défaut : `0`) : Indicateur de situation de handicap.
* `datecreated` (**DATETIME**)
* `datemodified` (**DATETIME**)
* `userId` (**INT**)
* `userIdmodified` (**INT**)
* `isdeleted` (**INT**, Par défaut : `0`)

### `personnemorale` (Spécialisation 1:1)
Contient les données relatives aux entreprises, institutions, associations ou églises partenaires.

* `personneId` (**INT**, PK, FK → `personne`) : Identifiant unique (partagé avec la table de base).
* `raisonsociale` (**VARCHAR(254)**) : Dénomination sociale complète de l'entité.
* `sigle` (**VARCHAR(254)**) : Acronyme ou diminutif officiel.
* `dateetablissement` (**DATETIME**) : Date de création ou de fondation de la structure.
* `datecreated` (**DATETIME**)
* `datemodified` (**DATETIME**)
* `userId` (**INT**)
* `userIdmodified` (**INT**)
* `isdeleted` (**INT**)

---

## 2. Module : Membres & Structures Internes

Ce module gère l'engagement des personnes au sein de la communauté et leur affectation dans les différents départements.

### `membre`
Enregistre le statut d'adhésion d'une personne à l'église.

* `membreId` (**INT**, PK, Auto-incrément) : Clé primaire.
* `personneId` (**INT**, FK → `personne`) : Lien obligatoire vers l'entité Personne.
* `statutId` (**INT**, Indexé) : Statut actuel (ex: En règle, Suspendu, Visiteur régulier).
* `organisationId` (**INT**, Indexé) : Organisation principale de rattachement.
* `identifiant` (**VARCHAR(50)**, Requis) : Identifiant unique métier.
* `matricule` (**VARCHAR(50)**) : Numéro de matricule officiel du membre.
* `code` (**VARCHAR(50)**) : Code interne ou badge.
* `dateentree` (**DATETIME**) : Date d'intégration ou de baptême/adhésion.
* `datesuspension` (**DATETIME**) : Date de début d'une éventuelle suspension.
* `datefin` (**DATETIME**) : Date de fin d'adhésion ou de départ.
* `estactif` (**INT**, Par défaut : `1`) : Indicateur d'activité (1 = Actif, 0 = Inactif).
* `questionnaire` (**INT**) : Suivi ou état d'un formulaire d'intégration.
* `datecreated` (**DATETIME**)
* `datemodified` (**DATETIME**)
* `userId` (**INT**)
* `userIdmodified` (**INT**)
* `isdeleted` (**INT**)

### `organisation`
Représente les structures internes, ministères, départements ou cellules de maison (ex: Chorale, Jeunesse, ÉcoDim).

* `organisationId` (**INT**, PK)
* *Note: Cette entité hérite ou contient structurellement des champs comme le Libellé, le Code et un `TypeorganisationId`*.

### `membreorganisation` (Table de liaison M:N)
Permet d'affecter les membres à un ou plusieurs départements/ministères internes.

* `membreOrganisationId` (**INT**, PK) : Clé primaire de la liaison.
* `membreId` (**INT**, FK → `membre`) : Le membre concerné.
* `organisationId` (**INT**, FK → `organisation`) : L'organisation associée.

---

## 3. Module : Événements & Participations

Gère la planification des activités de l'église (cultes, programmes, séminaires) et le suivi des présences.

### `evenement`
* `evenementId` (**INT**, PK)
* `typeEvenementId` (**INT**, FK → `typeEvenement`) : Catégorie de l'événement (ex: Culte, Conférence).
* *Champs additionnels non explicites dans le contexte mais structurellement requis (Date, Titre, Description...)*.

### `evenementparticipant`
Table de suivi des présences ou des inscriptions aux différents événements.

* `evenementParticipantId` (**INT**, PK)
* `evenementId` (**INT**, FK → `evenement`)
* *Liaison vers le participant (généralement adossé à `personneId` ou `membreId`)*.

---

## 4. Module : Sécurité & Habilitations (RBAC)

Modèle de sécurité basé sur les rôles (Role-Based Access Control) pour restreindre l'accès aux fonctionnalités de l'API.

* **`utilisateur`** : Compte applicatif disposant d'accès au système. Lié à un `Profil`.
* **`connexion`** : Suivi des logs, sessions et jetons d'authentification des utilisateurs.
* **`profil`** : Rôle ou groupe de sécurité (ex: SuperAdmin, Pasteur, Secrétaire, Comptable).
* **`fonctionnalite`** : Liste des modules ou des écrans de l'application.
* **`fonctionnalitetype`** : Classification ou regroupement des fonctionnalités.
* **`permission`** : Actions unitaires autorisées (ex: `CREATE`, `READ`, `UPDATE`, `DELETE`).
* **`profilfonctionnalite`** (Table Pivot) : Associe les modules accessibles à un profil spécifique.
* **`profilpermission`** (Table Pivot) : Associe les droits d'action précis à un profil spécifique.

---

## 5. Module : Référentiels Généraux (Lookups)

Tables dictionnaires servant à alimenter les listes déroulantes et à standardiser la saisie des données.

### `categoriesocioprofessionnelle`
* `categoriesocioprofessionnelleId` (**INT**, PK)
* `identifiant` (**VARCHAR(50)**)
* `libelle` (**VARCHAR(254)**)
* `description` (**VARCHAR(254)**)
* `taux` (**DECIMAL(20,6)**)
* `isdeleted` (**INT(11)**)

### `devise`
Permet la gestion multi-devises pour la traçabilité des flux financiers (offrandes, dîmes, dons).

* `deviseId` (**INT**, PK)
* `devise` (**VARCHAR(50)**, Unique) : Nom de la devise.
* `monnaie` (**VARCHAR(50)**) : Symbole ou libellé court.
* `monnaielettre` (**VARCHAR(100)**) : Libellé en toutes lettres.
* `code` (**VARCHAR(50)**)
* `codeIso` (**VARCHAR(50)**) : Code standardisé (ex: XOF, EUR, USD).
* `dollartx` (**DECIMAL(10,4)**) : Taux de conversion Dollar.
* `eurotx` (**DECIMAL(10,4)**) : Taux de conversion Euro.
* `fcfatx` (**DECIMAL(10,4)**) : Taux de conversion FCFA.
* `image` (**BLOB / TEXT**, Requis) : Icône ou drapeau représentant la devise.
* `isdeleted` (**TINYINT**)

### Autres dictionnaires standards (Clé Primaire `Id`) :
* **Géographie** : `pays`, `ville`.
* **Typologies** : `typepersonne`, `typeorganisation`, `typeEvenement`.
* **Profils individuels** : `profession`, `religion`, `situationmatrimoniale`, `groupesanguin`, `langue`.
* **Divers** : `modecontact` (Téléphone, E-mail, WhatsApp), `statut` (États d'avancement/validation), `domaine`.

---

## Règles d'intégrité et contraintes notables

1.  **Contrainte d'Unicité** : Le champ `devise` dans la table `devise` possède un index unique.
2.  **Héritage Explicite** : Les tables `personnephysique` et `personnemorale` partagent exactement la même clé primaire `personneId` générée en amont par la table `personne`.
3.  **Comportement de suppression** : La relation de généralisation est configurée avec `DeleteBehavior.ClientSetNull` lors de la suppression d'une entité fille pour préserver la cohérence des entités globales sans suppression en cascade non maîtrisée par le serveur SQL.