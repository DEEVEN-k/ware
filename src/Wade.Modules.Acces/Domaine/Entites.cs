namespace Wade.Modules.Acces.Domaine;

/// <summary>Une personne qui se connecte. Ses droits dépendent de son rattachement (organisation ou cabinet).</summary>
public sealed class Utilisateur
{
    public Guid Id { get; init; }
    public required string Courriel { get; set; }
    public required string NomComplet { get; set; }
    public bool DoubleAuthActive { get; set; }
    public bool Actif { get; set; } = true;
    public DateTimeOffset? DerniereConnexion { get; set; }
}

/// <summary>Le client qui tient son registre ; unité de cloisonnement des données.</summary>
public sealed class Organisation
{
    public Guid Id { get; init; }
    public required string Denomination { get; set; }
    public string? FormeJuridique { get; set; }
    public string? IdentifiantFiscal { get; set; }
    public string? Rccm { get; set; }
    public string? Adresse { get; set; }
    public string? Secteur { get; set; }
    public string? TrancheEffectif { get; set; }
    public required string PaysEtablissement { get; set; }
    public bool NaturePublique { get; set; }
    public bool MissionServicePublic { get; set; }
    public bool VisaActive { get; set; } = true;
    public bool CircuitFusionne { get; set; }
    public Guid? GroupeParentId { get; set; }
}

/// <summary>Un service ou une direction : l'unité de périmètre (G04, « P »).</summary>
public sealed class ServiceDirection
{
    public Guid Id { get; init; }
    public Guid OrganisationId { get; init; }
    public required string Libelle { get; set; }
    public Guid? ParentId { get; set; }
}

/// <summary>Le rattachement d'une personne à une organisation, avec ses rôles cumulables (G04).</summary>
public sealed class MembreOrganisation
{
    public Guid UtilisateurId { get; init; }
    public Guid OrganisationId { get; set; }
    public List<RoleOrganisation> Roles { get; set; } = [];
    public List<Guid> PerimetreServices { get; set; } = [];
}

/// <summary>Un cabinet de conseil. Sa propre conformité est tenue dans une organisation ordinaire.</summary>
public sealed class Cabinet
{
    public Guid Id { get; init; }
    public required string Denomination { get; set; }
    public Guid OrganisationPropreId { get; set; }
    public bool AccesDossierPropreOuvert { get; set; }
}

/// <summary>Le rattachement d'un consultant à son cabinet.</summary>
public sealed class MembreCabinet
{
    public Guid UtilisateurId { get; init; }
    public Guid CabinetId { get; set; }
    public RoleCabinet Role { get; set; }
}

/// <summary>Le mandat consenti par une organisation à un cabinet (G05).</summary>
public sealed class Mandat
{
    public Guid Id { get; init; }
    public Guid OrganisationId { get; init; }
    public Guid CabinetId { get; init; }
    public NiveauMandat Niveau { get; set; }
    public PorteeMandat Portee { get; set; }
    public List<Guid> ServicesOuEntites { get; set; } = [];
    public DateOnly DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }
    public StatutMandat Statut { get; set; }
    public List<ActionReservable> ActionsReservees { get; set; } = [];
    public Guid? AccepteParId { get; set; }
    public DateTimeOffset? AccepteLe { get; set; }
}

/// <summary>Un consultant affecté à un mandat.</summary>
public sealed class AffectationConsultant
{
    public Guid MandatId { get; init; }
    public Guid UtilisateurId { get; init; }
    public bool OpposeeParOrganisation { get; set; }
    public DateTimeOffset AffecteLe { get; set; }
}
