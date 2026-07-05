namespace ChurchManager.Api.Models.Settings;

public class ParametreGeneral
{
    public int ParametreGeneralId { get; set; }
    public string Cle { get; set; } = string.Empty;
    public string Valeur { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
}
