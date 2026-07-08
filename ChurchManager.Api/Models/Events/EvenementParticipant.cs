namespace ChurchManager.Api.Models.Events;

public class EvenementParticipant
{
    public int EvenementParticipantId { get; set; }

    public int EvenementId { get; set; }

    public int? MembreId { get; set; }

    public int? PersonneId { get; set; }

    public string StatutParticipation { get; set; } = "Confirmé"; // Confirmé, En attente, Refusé, Annulé

    public bool EstPresent { get; set; } = false;

    public DateTime? DateArrivee { get; set; }

    public DateTime? DateDepart { get; set; }

    public string? Remarques { get; set; }

    public int NombreAccompagnants { get; set; } = 0;

    public DateTime? DateCreation { get; set; } = DateTime.UtcNow;

    public int? CreatedByUtilisateurId { get; set; }

    public DateTime? DateModification { get; set; }

    public int? ModifiedByUtilisateurId { get; set; }

    // Navigation properties
    public Evenement? Evenement { get; set; }
}
