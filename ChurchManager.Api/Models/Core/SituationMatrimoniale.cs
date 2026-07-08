namespace ChurchManager.Api.Models.Core;

public class SituationMatrimoniale
{
    public int SituationMatrimonialeId { get; set; }
    public string Code { get; set; } = string.Empty; // CEL, MAR, VEU, DIV
    public string Libelle { get; set; } = string.Empty; // Célibataire, Marié(e), Veuf(ve), Divorcé(e)
    public string? Description { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
}
