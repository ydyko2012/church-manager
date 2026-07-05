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
    }
}
