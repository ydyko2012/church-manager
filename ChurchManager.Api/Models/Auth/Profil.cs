namespace ChurchManager.Api.Models.Auth;

public class Profil
{
    public int ProfilId { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
    public ICollection<ProfilPermission> ProfilPermissions { get; set; } = new List<ProfilPermission>();
    public ICollection<ProfilFonctionnalite> ProfilFonctionnalites { get; set; } = new List<ProfilFonctionnalite>();
}
