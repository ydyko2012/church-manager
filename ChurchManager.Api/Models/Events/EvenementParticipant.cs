namespace ChurchManager.Api.Models.Events;

public class EvenementParticipant
{
    public int EvenementParticipantId { get; set; }
    public int EvenementId { get; set; }
    public int? MembreId { get; set; }
    public int? PersonneId { get; set; }
    public bool Presence { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    public Evenement? Evenement { get; set; }
}
