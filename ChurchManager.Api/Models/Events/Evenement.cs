using ChurchManager.Api.Models.Core;
using ChurchManager.Api.Models.Members;

namespace ChurchManager.Api.Models.Events;

public class Evenement
{
    public int EvenementId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Titre { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime DateEvenement { get; set; }

    public TimeSpan? HeureDebut { get; set; }

    public TimeSpan? HeureFin { get; set; }

    public string? Lieu { get; set; }

    public string? AdresseComplete { get; set; }

    public string? Ville { get; set; }

    public string? CodePostal { get; set; }

    public string? LocalisationMap { get; set; }

    public int? TypeEvenementId { get; set; }

    public int? OrganisationId { get; set; }

    public string StatutEvenement { get; set; } = "Planifié"; // Planifié, En cours, Terminé, Annulé

    public int CapaciteMaximum { get; set; } = 0; // 0 = unlimited

    public bool EstPublic { get; set; } = true;

    public bool EstVirtuel { get; set; } = false;

    public string? LienVirtuel { get; set; }

    public DateTime? DateCreation { get; set; } = DateTime.UtcNow;

    public int? CreatedByUtilisateurId { get; set; }

    public DateTime? DateModification { get; set; }

    public int? ModifiedByUtilisateurId { get; set; }

    // Navigation properties
    public TypeEvenement? TypeEvenementNav { get; set; }

    public Organisation? OrganisationNav { get; set; }

    public ICollection<EvenementParticipant> Participants { get; set; } = new List<EvenementParticipant>();

    public int IsDeleted { get; set; }
}
