namespace ChurchManager.Api.Models.Auth;

public class Utilisateur
{
    public int UtilisateurId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int ProfilId { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public Profil? Profil { get; set; }
}
