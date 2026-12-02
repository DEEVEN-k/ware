using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Acces.Domaine;
using Wade.Modules.Acces.Persistance;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Acces.Seeding;

/// <summary>
/// Jeu de démonstration du module Accès (<c>demo/demo-acces.json</c>). Refusé en production.
/// Les règles de G04 et G05 sont vérifiées avant l'écriture : un jeu de démonstration qui les
/// enfreindrait montrerait une application dans un état impossible.
/// </summary>
public sealed class DemonstrationAccesSeeder : ISeeder
{
    public const string Fichier = "demo/demo-acces.json";

    private static readonly JsonSerializerOptions OptionsJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public string Nom => "acces.demonstration";
    public int Ordre => 900;
    public bool DemonstrationSeulement => true;

    public IReadOnlyList<string> Sources(SourcesSeed sources) => [Fichier];

    public async Task<ResultatSeed> ExecuterAsync(ContexteSeed contexte, CancellationToken annulation)
    {
        Jeu jeu;
        try
        {
            jeu = JsonSerializer.Deserialize<Jeu>(contexte.Sources.LireTexte(Fichier), OptionsJson)
                ?? throw new SeedException($"{Fichier} : vide.");
        }
        catch (JsonException ex)
        {
            throw new SeedException($"{Fichier} : {ex.Message}", ex);
        }

        Verifier(jeu, contexte.Sources.Juridictions());

        var utilisateurs = jeu.Utilisateurs.Select(u => new Utilisateur
        {
            Id = u.Id, Courriel = u.Courriel, NomComplet = u.NomComplet, DoubleAuthActive = u.DoubleAuthActive,
        }).ToList();
        var organisations = jeu.Organisations.Select(o => new Organisation
        {
            Id = o.Id, Denomination = o.Denomination, FormeJuridique = o.FormeJuridique, IdentifiantFiscal = o.IdentifiantFiscal,
            Rccm = o.Rccm, Adresse = o.Adresse, Secteur = o.Secteur, TrancheEffectif = o.TrancheEffectif,
            PaysEtablissement = o.PaysEtablissement, NaturePublique = o.NaturePublique, MissionServicePublic = o.MissionServicePublic,
            VisaActive = o.VisaActive, CircuitFusionne = o.CircuitFusionne, GroupeParentId = o.GroupeParentId,
        }).ToList();
        var services = jeu.Organisations.SelectMany(o => o.Services.Select(s => new ServiceDirection
        {
            Id = s.Id, OrganisationId = o.Id, Libelle = s.Libelle, ParentId = s.ParentId,
        })).ToList();
        var membresOrg = jeu.Organisations.SelectMany(o => o.Membres.Select(m => new MembreOrganisation
        {
            UtilisateurId = m.UtilisateurId, OrganisationId = o.Id, Roles = [.. m.Roles], PerimetreServices = [.. m.Perimetre],
        })).ToList();
        var cabinets = jeu.Cabinets.Select(c => new Cabinet
        {
            Id = c.Id, Denomination = c.Denomination, OrganisationPropreId = c.OrganisationPropreId,
        }).ToList();
        var membresCab = jeu.Cabinets.SelectMany(c => c.Membres.Select(m => new MembreCabinet
        {
            UtilisateurId = m.UtilisateurId, CabinetId = c.Id, Role = m.Role,
        })).ToList();
        var mandats = jeu.Mandats.Select(m => new Mandat
        {
            Id = m.Id, OrganisationId = m.OrganisationId, CabinetId = m.CabinetId, Niveau = m.Niveau, Portee = m.Portee,
            ServicesOuEntites = [.. m.ServicesOuEntites], DateDebut = m.DateDebut, DateFin = m.DateFin, Statut = m.Statut,
            ActionsReservees = [.. m.ActionsReservees], AccepteParId = m.AccepteParId,
            AccepteLe = m.AccepteParId is null ? null : new DateTimeOffset(m.DateDebut.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
        }).ToList();
        var affectations = jeu.Mandats.SelectMany(m => m.Affectations.Select(a => new AffectationConsultant
        {
            MandatId = m.Id, UtilisateurId = a.UtilisateurId, OpposeeParOrganisation = a.OpposeeParOrganisation,
            AffecteLe = new DateTimeOffset(m.DateDebut.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
        })).ToList();

        await using var db = await contexte.OuvrirAsync(AccesDbContext.Creer, annulation);
        var r = new ResultatSeed();

        // Ordre imposé par les clés étrangères.
        await Synchroniser(db, db.Utilisateurs, utilisateurs, x => x.Id, x => new { x.Courriel, x.NomComplet, x.DoubleAuthActive, x.Actif }, "Utilisateur");
        await Synchroniser(db, db.Organisations, organisations, x => x.Id,
            x => new { x.Denomination, x.FormeJuridique, x.IdentifiantFiscal, x.Rccm, x.Adresse, x.Secteur, x.TrancheEffectif, x.PaysEtablissement, x.NaturePublique, x.MissionServicePublic, x.VisaActive, x.CircuitFusionne, x.GroupeParentId },
            "Organisation");
        await Synchroniser(db, db.Services, services, x => x.Id, x => new { x.OrganisationId, x.Libelle, x.ParentId }, "Service");
        await Synchroniser(db, db.MembresOrganisation, membresOrg, x => x.UtilisateurId, x => new { x.OrganisationId, x.Roles, x.PerimetreServices }, "Membre d'organisation");
        await Synchroniser(db, db.Cabinets, cabinets, x => x.Id, x => new { x.Denomination, x.OrganisationPropreId, x.AccesDossierPropreOuvert }, "Cabinet");
        await Synchroniser(db, db.MembresCabinet, membresCab, x => x.UtilisateurId, x => new { x.CabinetId, x.Role }, "Membre de cabinet");
        await Synchroniser(db, db.Mandats, mandats, x => x.Id,
            x => new { x.Niveau, x.Portee, x.ServicesOuEntites, x.DateDebut, x.DateFin, x.Statut, x.ActionsReservees, x.AccepteParId }, "Mandat");
        await Synchroniser(db, db.Affectations, affectations, x => (x.MandatId, x.UtilisateurId), x => new { x.OpposeeParOrganisation }, "Affectation");
        return r;

        async Task Synchroniser<T, TCle>(AccesDbContext d, DbSet<T> s, List<T> attendus, Func<T, TCle> cle, Func<T, object> signature, string libelle)
            where T : class
            where TCle : notnull
        {
            await Synchronisation.SynchroniserAsync(d, s, attendus, cle, signature, r, libelle, annulation);
            await d.SaveChangesAsync(annulation);
        }
    }

    /// <summary>Règles de G04 et G05 que le jeu doit respecter.</summary>
    private static void Verifier(Jeu jeu, IReadOnlyList<string> juridictions)
    {
        var erreurs = new List<string>();
        var utilisateurs = jeu.Utilisateurs.Select(u => u.Id).ToHashSet();
        var rattachements = jeu.Organisations.SelectMany(o => o.Membres.Select(m => m.UtilisateurId))
            .Concat(jeu.Cabinets.SelectMany(c => c.Membres.Select(m => m.UtilisateurId))).ToList();

        // G04 : tout compte est rattaché à une seule organisation ou à un seul cabinet.
        erreurs.AddRange(rattachements.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => $"l'utilisateur {g.Key} a plusieurs rattachements (G04)"));
        erreurs.AddRange(rattachements.Where(u => !utilisateurs.Contains(u)).Select(u => $"rattachement d'un utilisateur inconnu : {u}"));

        foreach (var o in jeu.Organisations)
        {
            if (!juridictions.Contains(o.PaysEtablissement))
            {
                erreurs.Add($"{o.Denomination} : pays « {o.PaysEtablissement} » sans référentiel");
            }

            var servicesOrg = o.Services.Select(s => s.Id).ToHashSet();
            erreurs.AddRange(o.Services.Where(s => s.ParentId is { } p && !servicesOrg.Contains(p)).Select(s => $"{o.Denomination} : parent inconnu pour « {s.Libelle} »"));
            foreach (var m in o.Membres)
            {
                if (m.Roles.Count == 0)
                {
                    erreurs.Add($"{o.Denomination} : membre {m.UtilisateurId} sans rôle");
                }

                // G04 : le contributeur métier agit dans un périmètre de services (« P »).
                if (m.Roles.Contains(RoleOrganisation.ContributeurMetier) && m.Perimetre.Count == 0)
                {
                    erreurs.Add($"{o.Denomination} : contributeur métier {m.UtilisateurId} sans périmètre (G04)");
                }

                erreurs.AddRange(m.Perimetre.Where(s => !servicesOrg.Contains(s)).Select(s => $"{o.Denomination} : périmètre hors de l'organisation ({s})"));
            }

            if (o.Membres.Count > 0 && !o.Membres.Any(m => m.Roles.Contains(RoleOrganisation.AdministrateurOrganisation)))
            {
                erreurs.Add($"{o.Denomination} : aucun administrateur");
            }
        }

        var organisations = jeu.Organisations.ToDictionary(o => o.Id);
        erreurs.AddRange(jeu.Cabinets.Where(c => !organisations.ContainsKey(c.OrganisationPropreId)).Select(c => $"{c.Denomination} : organisation propre inconnue"));

        foreach (var m in jeu.Mandats)
        {
            var cabinet = jeu.Cabinets.SingleOrDefault(c => c.Id == m.CabinetId);
            if (!organisations.TryGetValue(m.OrganisationId, out var org) || cabinet is null)
            {
                erreurs.Add($"mandat {m.Id} : organisation ou cabinet inconnu");
                continue;
            }

            // G05 : un cabinet ne se mandate pas lui-même sur son dossier propre.
            if (cabinet.OrganisationPropreId == org.Id)
            {
                erreurs.Add($"mandat {m.Id} : un cabinet ne peut être mandaté sur son propre dossier");
            }

            if (m.Portee == PorteeMandat.ServicesOuDirections)
            {
                var servicesOrg = org.Services.Select(s => s.Id).ToHashSet();
                if (m.ServicesOuEntites.Count == 0 || m.ServicesOuEntites.Any(s => !servicesOrg.Contains(s)))
                {
                    erreurs.Add($"mandat {m.Id} : services absents ou hors de l'organisation (G05)");
                }
            }

            // G05 : le mandat est exprès, accepté par un administrateur de l'organisation.
            if (m.Statut is StatutMandat.Actif or StatutMandat.Accepte &&
                !org.Membres.Any(x => x.UtilisateurId == m.AccepteParId && x.Roles.Contains(RoleOrganisation.AdministrateurOrganisation)))
            {
                erreurs.Add($"mandat {m.Id} : actif sans acceptation par un administrateur de l'organisation (G05)");
            }

            if (m.DateFin is { } fin && fin < m.DateDebut)
            {
                erreurs.Add($"mandat {m.Id} : fin avant le début");
            }

            var consultants = cabinet.Membres.Select(x => x.UtilisateurId).ToHashSet();
            erreurs.AddRange(m.Affectations.Where(a => !consultants.Contains(a.UtilisateurId)).Select(a => $"mandat {m.Id} : {a.UtilisateurId} n'est pas membre du cabinet"));
        }

        if (erreurs.Count > 0)
        {
            throw new SeedException($"{Fichier} enfreint les règles d'accès :\n  - " + string.Join("\n  - ", erreurs));
        }
    }

    private sealed record Jeu(JsonElement Meta, List<UtilisateurDto> Utilisateurs, List<OrganisationDto> Organisations, List<CabinetDto> Cabinets, List<MandatDto> Mandats);

    private sealed record UtilisateurDto(Guid Id, string Courriel, string NomComplet, bool DoubleAuthActive);

    private sealed record OrganisationDto(
        Guid Id, string Denomination, string PaysEtablissement, List<ServiceDto> Services, List<MembreOrgDto> Membres,
        string? FormeJuridique = null, string? IdentifiantFiscal = null, string? Rccm = null, string? Adresse = null,
        string? Secteur = null, string? TrancheEffectif = null, bool NaturePublique = false, bool MissionServicePublic = false,
        bool VisaActive = true, bool CircuitFusionne = false, Guid? GroupeParentId = null);

    private sealed record ServiceDto(Guid Id, string Libelle, Guid? ParentId = null);

    private sealed record MembreOrgDto(Guid UtilisateurId, List<RoleOrganisation> Roles, List<Guid>? PerimetreServices = null)
    {
        public List<Guid> Perimetre => PerimetreServices ?? [];
    }

    private sealed record CabinetDto(Guid Id, string Denomination, Guid OrganisationPropreId, List<MembreCabDto> Membres);

    private sealed record MembreCabDto(Guid UtilisateurId, RoleCabinet Role);

    private sealed record MandatDto(
        Guid Id, Guid OrganisationId, Guid CabinetId, NiveauMandat Niveau, PorteeMandat Portee, List<Guid> ServicesOuEntites,
        DateOnly DateDebut, DateOnly? DateFin, StatutMandat Statut, List<ActionReservable> ActionsReservees, Guid? AccepteParId,
        List<AffectationDto> Affectations);

    private sealed record AffectationDto(Guid UtilisateurId, bool OpposeeParOrganisation = false);
}
