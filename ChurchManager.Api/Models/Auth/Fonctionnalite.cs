namespace ChurchManager.Api.Models.Auth;

public class Fonctionnalite
{
    public int FonctionnaliteId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Libelle { get; set; } = string.Empty;
    public string? Type { get; set; }
    public ICollection<ProfilFonctionnalite> ProfilFonctionnalites { get; set; } = new List<ProfilFonctionnalite>();
}
