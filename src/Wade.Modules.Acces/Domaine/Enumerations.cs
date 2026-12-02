namespace Wade.Modules.Acces.Domaine;

/// <summary>Les cinq rôles d'une organisation (matrice G04 § 1).</summary>
public enum RoleOrganisation
{
    AdministrateurOrganisation,
    Correspondant,
    ResponsableTraitement,
    ContributeurMetier,
    LecteurAuditeur,
}

/// <summary>Les rôles d'un cabinet (G04 § 2).</summary>
public enum RoleCabinet
{
    AdministrateurCabinet,
    ConsultantReferent,
    ConsultantContributeur,
    ConsultantLecteur,
}

/// <summary>Niveau d'un mandat : il plafonne les droits du consultant (G05).</summary>
public enum NiveauMandat
{
    Consultation,
    Contribution,
    PilotageComplet,
}

/// <summary>Portée d'un mandat (G05 § 1).</summary>
public enum PorteeMandat
{
    TouteLOrganisation,
    ServicesOuDirections,
    EntitesDuGroupe,
}

/// <summary>Cycle de vie d'un mandat (G03).</summary>
public enum StatutMandat
{
    Demande,
    Accepte,
    Refuse,
    Actif,
    Suspendu,
    Revoque,
    Expire,
}

/// <summary>Actions que l'organisation garde pour elle, quel que soit le mandat (G05).</summary>
public enum ActionReservable
{
    VisaAvantDepot,
    NotificationViolation,
    RevocationMandat,
}
