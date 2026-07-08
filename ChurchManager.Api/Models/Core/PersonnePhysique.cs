namespace ChurchManager.Api.Models.Core;

public class PersonnePhysique
{
    public int PersonneId { get; set; }
    public string? Nom { get; set; }
    public string? Prenom { get; set; }
    public string? NomCourant { get; set; }
    public string? NomJeuneFille { get; set; }
    public string? Civilite { get; set; }
    
    // Nouveaux champs Phase 1
    public byte[]? Photo { get; set; }
    public string? Image { get; set; }
    
    public int? SexeId { get; set; }
    public DateOnly? DateNaissance { get; set; }
    public string? LieuNaissance { get; set; }
    public int? LieuNaissanceId { get; set; }
    public int? NationaliteId { get; set; }
    public int? GroupeSanguinId { get; set; }
    public int? ReligionId { get; set; }
    public int? ProfessionId { get; set; }
    public int? SituationMatrimonialeId { get; set; }
    public int? FonctionId { get; set; }
    public int? PrincipalId { get; set; }
    public bool Gaucher { get; set; }
    public bool Handicap { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    public Personne? Personne { get; set; }
}
