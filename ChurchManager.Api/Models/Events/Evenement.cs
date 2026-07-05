namespace ChurchManager.Api.Models.Events;

public class Evenement
{
    public int EvenementId { get; set; }
    public int? TypeEvenementId { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Lieu { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public int IsDeleted { get; set; }
    public ICollection<EvenementParticipant> Participants { get; set; } = new List<EvenementParticipant>();
}
