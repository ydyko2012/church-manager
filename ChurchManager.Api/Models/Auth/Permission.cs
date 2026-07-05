namespace ChurchManager.Api.Models.Auth;

public class Permission
{
    public int PermissionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ICollection<ProfilPermission> ProfilPermissions { get; set; } = new List<ProfilPermission>();
}
