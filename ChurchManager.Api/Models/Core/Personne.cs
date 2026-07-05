namespace ChurchManager.Api.Models.Core;

public class Personne
{
    public int PersonneId { get; set; }
    public string Identifiant { get; set; } = "0";
    public string NomCourant { get; set; } = string.Empty;
    public string? Image { get; set; }
    public byte[]? Photo { get; set; }
    public string TypePersonne { get; set; } = "Physique";
    public int? SecteurActiviteId { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    public PersonnePhysique? PersonnePhysique { get; set; }
    public PersonneMorale? PersonneMorale { get; set; }
}
