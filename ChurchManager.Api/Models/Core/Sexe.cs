namespace ChurchManager.Api.Models.Core;

public class Sexe
{
    public int SexeId { get; set; }
    public string Code { get; set; } = string.Empty; // M, F
    public string Libelle { get; set; } = string.Empty; // Masculin, Féminin
    public string? Description { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
}
