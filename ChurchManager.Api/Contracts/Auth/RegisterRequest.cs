using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Contracts.Auth;

public class RegisterRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public int? ProfilId { get; set; }
}
