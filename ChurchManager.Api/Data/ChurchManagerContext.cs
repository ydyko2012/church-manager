using ChurchManager.Api.Models.Auth;
using ChurchManager.Api.Models.Core;
using ChurchManager.Api.Models.Events;
using ChurchManager.Api.Models.Members;
using ChurchManager.Api.Models.Settings;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Data;

public class ChurchManagerContext(DbContextOptions<ChurchManagerContext> options) : DbContext(options)
{
    public DbSet<Personne> Personnes => Set<Personne>();
    public DbSet<PersonnePhysique> PersonnesPhysiques => Set<PersonnePhysique>();
    public DbSet<PersonneMorale> PersonnesMorales => Set<PersonneMorale>();
    public DbSet<Membre> Membres => Set<Membre>();
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<MembreOrganisation> MembreOrganisations => Set<MembreOrganisation>();
    public DbSet<Evenement> Evenements => Set<Evenement>();
    public DbSet<EvenementParticipant> EvenementParticipants => Set<EvenementParticipant>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Profil> Profils => Set<Profil>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Fonctionnalite> Fonctionnalites => Set<Fonctionnalite>();
    public DbSet<ProfilPermission> ProfilPermissions => Set<ProfilPermission>();
    public DbSet<ProfilFonctionnalite> ProfilFonctionnalites => Set<ProfilFonctionnalite>();
    public DbSet<Devise> Devises => Set<Devise>();
    public DbSet<CategorieSocioProfessionnelle> CategoriesSocioProfessionnelles => Set<CategorieSocioProfessionnelle>();
    public DbSet<ParametreGeneral> ParametresGeneraux => Set<ParametreGeneral>();
    
    // Phase 1 - Nouvelles tables de référence
    public DbSet<Sexe> Sexes => Set<Sexe>();
    public DbSet<SituationMatrimoniale> SituationsMatrimoniales => Set<SituationMatrimoniale>();
    public DbSet<ModeContact> ModeContacts => Set<ModeContact>();
    
    // Phase 2 - Organisation enrichment
    public DbSet<TypeOrganisation> TypeOrganisations => Set<TypeOrganisation>();

    // Phase 3 - Events enrichment
    public DbSet<TypeEvenement> TypeEvenements => Set<TypeEvenement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Personne>(entity =>
        {
            entity.HasKey(p => p.PersonneId);
            entity.Property(p => p.Identifiant).HasMaxLength(50).IsRequired();
            entity.Property(p => p.NomCourant).HasMaxLength(254);
            entity.HasIndex(p => p.NomCourant);
        });

        modelBuilder.Entity<PersonnePhysique>(entity =>
        {
            entity.HasKey(p => p.PersonneId);
            entity.HasOne(p => p.Personne)
                .WithOne(p => p.PersonnePhysique)
                .HasForeignKey<PersonnePhysique>(p => p.PersonneId);
        });

        modelBuilder.Entity<PersonneMorale>(entity =>
        {
            entity.HasKey(p => p.PersonneId);
            entity.HasOne(p => p.Personne)
                .WithOne(p => p.PersonneMorale)
                .HasForeignKey<PersonneMorale>(p => p.PersonneId);
        });

        modelBuilder.Entity<Membre>(entity =>
        {
            entity.HasKey(m => m.MembreId);
            entity.Property(m => m.Identifiant).HasMaxLength(50).IsRequired();
            entity.HasIndex(m => m.Identifiant).IsUnique();
            entity.HasOne(m => m.Personne)
                .WithMany()
                .HasForeignKey(m => m.PersonneId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(m => m.OrganisationPrincipale)
                .WithMany()
                .HasForeignKey(m => m.OrganisationId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MembreOrganisation>(entity =>
        {
            entity.HasKey(mo => mo.MembreOrganisationId);
            entity.HasOne(mo => mo.Membre)
                .WithMany(m => m.MembreOrganisations)
                .HasForeignKey(mo => mo.MembreId);
            entity.HasOne(mo => mo.Organisation)
                .WithMany(o => o.MembreOrganisations)
                .HasForeignKey(mo => mo.OrganisationId);
            entity.HasIndex(mo => new { mo.MembreId, mo.OrganisationId }).IsUnique();
        });

        modelBuilder.Entity<Organisation>(entity =>
        {
            entity.HasKey(o => o.OrganisationId);
            entity.Property(o => o.Libelle).HasMaxLength(254).IsRequired();
            entity.Property(o => o.Code).HasMaxLength(50);
        });

        modelBuilder.Entity<Evenement>(entity =>
        {
            entity.HasKey(e => e.EvenementId);
            entity.Property(e => e.Titre).HasMaxLength(254).IsRequired();
        });

        modelBuilder.Entity<EvenementParticipant>(entity =>
        {
            entity.HasKey(ep => ep.EvenementParticipantId);
            entity.HasOne(ep => ep.Evenement)
                .WithMany(e => e.Participants)
                .HasForeignKey(ep => ep.EvenementId);
        });

        modelBuilder.Entity<Profil>(entity =>
        {
            entity.HasKey(p => p.ProfilId);
            entity.Property(p => p.Libelle).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(u => u.UtilisateurId);
            entity.Property(u => u.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasOne(u => u.Profil)
                .WithMany(p => p.Utilisateurs)
                .HasForeignKey(u => u.ProfilId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(p => p.PermissionId);
            entity.Property(p => p.Code).HasMaxLength(100).IsRequired();
            entity.HasIndex(p => p.Code).IsUnique();
        });

        modelBuilder.Entity<Fonctionnalite>(entity =>
        {
            entity.HasKey(f => f.FonctionnaliteId);
            entity.Property(f => f.Code).HasMaxLength(100).IsRequired();
            entity.HasIndex(f => f.Code).IsUnique();
        });

        modelBuilder.Entity<ProfilPermission>(entity =>
        {
            entity.HasKey(pp => new { pp.ProfilId, pp.PermissionId });
            entity.HasOne(pp => pp.Profil)
                .WithMany(p => p.ProfilPermissions)
                .HasForeignKey(pp => pp.ProfilId);
            entity.HasOne(pp => pp.Permission)
                .WithMany(p => p.ProfilPermissions)
                .HasForeignKey(pp => pp.PermissionId);
        });

        modelBuilder.Entity<ProfilFonctionnalite>(entity =>
        {
            entity.HasKey(pf => new { pf.ProfilId, pf.FonctionnaliteId });
            entity.HasOne(pf => pf.Profil)
                .WithMany(p => p.ProfilFonctionnalites)
                .HasForeignKey(pf => pf.ProfilId);
            entity.HasOne(pf => pf.Fonctionnalite)
                .WithMany(f => f.ProfilFonctionnalites)
                .HasForeignKey(pf => pf.FonctionnaliteId);
        });

        modelBuilder.Entity<Devise>(entity =>
        {
            entity.HasKey(d => d.DeviseId);
            entity.Property(d => d.Nom).HasMaxLength(50).IsRequired();
            entity.Property(d => d.DollarTx).HasPrecision(10, 4);
            entity.Property(d => d.EuroTx).HasPrecision(10, 4);
            entity.Property(d => d.Fcfatx).HasPrecision(10, 4);
            entity.HasIndex(d => d.Nom).IsUnique();
        });

        modelBuilder.Entity<CategorieSocioProfessionnelle>(entity =>
        {
            entity.HasKey(c => c.CategorieSocioProfessionnelleId);
            entity.Property(c => c.Libelle).HasMaxLength(254).IsRequired();
            entity.Property(c => c.Taux).HasPrecision(20, 6);
        });

        modelBuilder.Entity<ParametreGeneral>(entity =>
        {
            entity.HasKey(p => p.ParametreGeneralId);
            entity.Property(p => p.Cle).HasMaxLength(100).IsRequired();
            entity.HasIndex(p => p.Cle).IsUnique();
            entity.Property(p => p.Valeur).IsRequired();
        });

        // ============ PHASE 1 - Nouvelles tables de référence ============
        
        modelBuilder.Entity<Sexe>(entity =>
        {
            entity.HasKey(s => s.SexeId);
            entity.Property(s => s.Code).HasMaxLength(10).IsRequired();
            entity.Property(s => s.Libelle).HasMaxLength(100).IsRequired();
            entity.HasIndex(s => s.Code).IsUnique();
        });

        modelBuilder.Entity<SituationMatrimoniale>(entity =>
        {
            entity.HasKey(sm => sm.SituationMatrimonialeId);
            entity.Property(sm => sm.Code).HasMaxLength(10).IsRequired();
            entity.Property(sm => sm.Libelle).HasMaxLength(100).IsRequired();
            entity.HasIndex(sm => sm.Code).IsUnique();
        });

        modelBuilder.Entity<ModeContact>(entity =>
        {
            entity.HasKey(mc => mc.ModeContactId);
            entity.Property(mc => mc.TelephonePrincipal).HasMaxLength(20);
            entity.Property(mc => mc.TelephoneSecondaire).HasMaxLength(20);
            entity.Property(mc => mc.EmailProfessionnel).HasMaxLength(254);
            entity.Property(mc => mc.EmailPersonnel).HasMaxLength(254);
            entity.Property(mc => mc.FaxBureau).HasMaxLength(20);
            entity.Property(mc => mc.FaxDomicile).HasMaxLength(20);
            entity.Property(mc => mc.SiteWeb).HasMaxLength(254);
            entity.Property(mc => mc.AdressePostale).HasMaxLength(500);
            entity.Property(mc => mc.Quartier).HasMaxLength(254);
            entity.Property(mc => mc.AutreAdresse).HasMaxLength(500);
            entity.Property(mc => mc.LocalisationMap).HasMaxLength(500);
            entity.Property(mc => mc.Facebook).HasMaxLength(254);
            entity.Property(mc => mc.LinkedIn).HasMaxLength(254);
            entity.Property(mc => mc.WhatsApp).HasMaxLength(20);
            entity.Property(mc => mc.Instagram).HasMaxLength(254);
            entity.Property(mc => mc.Twitter).HasMaxLength(254);
            entity.Property(mc => mc.TikTok).HasMaxLength(254);
            
            entity.HasOne(mc => mc.Personne)
                .WithMany()
                .HasForeignKey(mc => mc.PersonneId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Update PersonnePhysique avec FK vers Sexe et SituationMatrimoniale
        modelBuilder.Entity<PersonnePhysique>(entity =>
        {
            entity.HasKey(p => p.PersonneId);
            entity.Property(p => p.Nom).HasMaxLength(254);
            entity.Property(p => p.Prenom).HasMaxLength(254);
            entity.Property(p => p.NomCourant).HasMaxLength(254);
            entity.Property(p => p.Civilite).HasMaxLength(50);
            entity.Property(p => p.NomJeuneFille).HasMaxLength(254);
            entity.Property(p => p.LieuNaissance).HasMaxLength(254);
            
            entity.HasOne(p => p.Personne)
                .WithOne(p => p.PersonnePhysique)
                .HasForeignKey<PersonnePhysique>(p => p.PersonneId);
        });

        // Update Membre avec FK vers Profession
        modelBuilder.Entity<Membre>(entity =>
        {
            entity.HasKey(m => m.MembreId);
            entity.Property(m => m.Identifiant).HasMaxLength(50).IsRequired();
            entity.Property(m => m.Matricule).HasMaxLength(50);
            entity.Property(m => m.Fonction).HasMaxLength(254);
            entity.HasIndex(m => m.Identifiant).IsUnique();
            entity.HasOne(m => m.Personne)
                .WithMany()
                .HasForeignKey(m => m.PersonneId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(m => m.OrganisationPrincipale)
                .WithMany()
                .HasForeignKey(m => m.OrganisationId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ============ PHASE 2 - Organisation enrichment ============
        
        modelBuilder.Entity<TypeOrganisation>(entity =>
        {
            entity.HasKey(to => to.TypeOrganisationId);
            entity.Property(to => to.Code).HasMaxLength(50).IsRequired();
            entity.Property(to => to.Libelle).HasMaxLength(100).IsRequired();
            entity.HasIndex(to => to.Code).IsUnique();
        });

        modelBuilder.Entity<Organisation>(entity =>
        {
            entity.HasKey(o => o.OrganisationId);
            entity.Property(o => o.Identifiant).HasMaxLength(50).IsRequired();
            entity.Property(o => o.Code).HasMaxLength(50).IsRequired();
            entity.Property(o => o.Libelle).HasMaxLength(254).IsRequired();
            entity.Property(o => o.NomCourant).HasMaxLength(254);
            entity.Property(o => o.RaisonSociale).HasMaxLength(254);
            entity.Property(o => o.Sigle).HasMaxLength(50);
            entity.Property(o => o.IdentifiantEglise).HasMaxLength(100);
            entity.Property(o => o.TelephonePrincipal).HasMaxLength(20);
            entity.Property(o => o.TelephoneSecondaire).HasMaxLength(20);
            entity.Property(o => o.EmailPrincipal).HasMaxLength(254);
            entity.Property(o => o.EmailSecondaire).HasMaxLength(254);
            entity.Property(o => o.SiteWeb).HasMaxLength(254);
            entity.Property(o => o.AdressePostale).HasMaxLength(500);
            entity.Property(o => o.Quartier).HasMaxLength(254);
            entity.Property(o => o.AutreAdresse).HasMaxLength(500);
            entity.Property(o => o.LocalisationMap).HasMaxLength(500);
            entity.Property(o => o.NumeroRegistre).HasMaxLength(100);
            
            entity.HasIndex(o => o.Code).IsUnique();
            entity.HasIndex(o => o.Identifiant).IsUnique();
            
            // Self-referencing: Organisation -> Organisation (parent-child)
            entity.HasOne(o => o.OrganisationSource)
                .WithMany(o => o.OrganisationsEnfants)
                .HasForeignKey(o => o.OrganisationSourceId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // FK to TypeOrganisation
            entity.HasOne(o => o.TypeOrganisationNav)
                .WithMany(t => t.Organisations)
                .HasForeignKey(o => o.TypeOrganisationId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MembreOrganisation>(entity =>
        {
            entity.HasKey(mo => mo.MembreOrganisationId);
            entity.Property(mo => mo.Fonction).HasMaxLength(254);
            entity.Property(mo => mo.Titre).HasMaxLength(254);
            
            entity.HasIndex(mo => new { mo.MembreId, mo.OrganisationId }).IsUnique();
            
            entity.HasOne(mo => mo.Membre)
                .WithMany(m => m.MembreOrganisations)
                .HasForeignKey(mo => mo.MembreId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(mo => mo.Organisation)
                .WithMany(o => o.MembreOrganisations)
                .HasForeignKey(mo => mo.OrganisationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Phase 3 - Events Module
        modelBuilder.Entity<TypeEvenement>(entity =>
        {
            entity.HasKey(e => e.TypeEvenementId);
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Libelle).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasMany(e => e.Evenements)
                .WithOne(ev => ev.TypeEvenementNav)
                .HasForeignKey(ev => ev.TypeEvenementId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Evenement>(entity =>
        {
            entity.HasKey(e => e.EvenementId);
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Titre).HasMaxLength(254).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Lieu).HasMaxLength(254);
            entity.Property(e => e.AdresseComplete).HasMaxLength(500);
            entity.Property(e => e.Ville).HasMaxLength(100);
            entity.Property(e => e.CodePostal).HasMaxLength(10);
            entity.Property(e => e.LocalisationMap).HasMaxLength(500);
            entity.Property(e => e.StatutEvenement).HasMaxLength(50);
            entity.Property(e => e.LienVirtuel).HasMaxLength(500);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.DateEvenement);
            entity.HasIndex(e => e.TypeEvenementId);
            entity.HasIndex(e => e.OrganisationId);

            entity.HasOne(e => e.TypeEvenementNav)
                .WithMany(t => t.Evenements)
                .HasForeignKey(e => e.TypeEvenementId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.OrganisationNav)
                .WithMany()
                .HasForeignKey(e => e.OrganisationId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Participants)
                .WithOne(p => p.Evenement)
                .HasForeignKey(p => p.EvenementId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EvenementParticipant>(entity =>
        {
            entity.HasKey(p => p.EvenementParticipantId);
            entity.Property(p => p.StatutParticipation).HasMaxLength(50);
            entity.Property(p => p.Remarques).HasMaxLength(500);
            entity.HasIndex(p => new { p.EvenementId, p.MembreId }).IsUnique();

            entity.HasOne(p => p.Evenement)
                .WithMany(e => e.Participants)
                .HasForeignKey(p => p.EvenementId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
