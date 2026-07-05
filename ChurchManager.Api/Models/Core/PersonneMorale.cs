namespace ChurchManager.Api.Models.Core;

public class PersonneMorale
{
    public int PersonneId { get; set; }
    public string? RaisonSociale { get; set; }
    public string? Sigle { get; set; }
    public DateTime? DateEtablissement { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    public Personne? Personne { get; set; }
}
