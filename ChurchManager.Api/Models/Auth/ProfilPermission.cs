namespace ChurchManager.Api.Models.Auth;

public class ProfilPermission
{
    public int ProfilId { get; set; }
    public int PermissionId { get; set; }
    public Profil? Profil { get; set; }
    public Permission? Permission { get; set; }
}
