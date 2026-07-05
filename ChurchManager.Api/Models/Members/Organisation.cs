namespace ChurchManager.Api.Models.Members;

public class Organisation
{
    public int OrganisationId { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? TypeOrganisation { get; set; }
    public string? Description { get; set; }
    public int IsDeleted { get; set; }
    public ICollection<MembreOrganisation> MembreOrganisations { get; set; } = new List<MembreOrganisation>();
}
