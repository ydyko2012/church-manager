namespace ChurchManager.Api.Models.Members;

public class MembreOrganisation
{
    public int MembreOrganisationId { get; set; }
    public int MembreId { get; set; }
    public int OrganisationId { get; set; }
    public Membre? Membre { get; set; }
    public Organisation? Organisation { get; set; }
}
