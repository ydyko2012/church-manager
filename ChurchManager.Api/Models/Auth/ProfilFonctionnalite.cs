namespace ChurchManager.Api.Models.Auth;

public class ProfilFonctionnalite
{
    public int ProfilId { get; set; }
    public int FonctionnaliteId { get; set; }
    public Profil? Profil { get; set; }
    public Fonctionnalite? Fonctionnalite { get; set; }
}
