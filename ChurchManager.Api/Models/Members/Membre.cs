using ChurchManager.Api.Models.Core;

namespace ChurchManager.Api.Models.Members;

public class Membre
{
    public int MembreId { get; set; }
    public int PersonneId { get; set; }
    public int? StatutId { get; set; }
    public int? OrganisationId { get; set; }
    public string Identifiant { get; set; } = string.Empty;
    public string? Matricule { get; set; }
    public string? Code { get; set; }
    public DateTime? DateEntree { get; set; }
    public DateTime? DateSuspension { get; set; }
    public DateTime? DateFin { get; set; }
    public bool EstActif { get; set; } = true;
    public int? Questionnaire { get; set; }
    
    // Nouveaux champs Phase 1
    public DateTime? DateBaptemeEau { get; set; }
    public DateTime? DateBaptemeFeu { get; set; }
    public string? Fonction { get; set; }
    public int? ProfessionId { get; set; }
    public int? EstUnEnfant { get; set; }
    
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    public Personne? Personne { get; set; }
    public Organisation? OrganisationPrincipale { get; set; }
    public ICollection<MembreOrganisation> MembreOrganisations { get; set; } = new List<MembreOrganisation>();
}
