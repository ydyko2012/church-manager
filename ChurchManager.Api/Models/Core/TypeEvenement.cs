using ChurchManager.Api.Models.Events;

namespace ChurchManager.Api.Models.Core;

public class TypeEvenement
{
    public int TypeEvenementId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Libelle { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public DateTime? DateModified { get; set; }

    public int? UserId { get; set; }

    public int? UserIdModified { get; set; }

    public int IsDeleted { get; set; } = 0;

    // Navigation properties
    public ICollection<Evenement> Evenements { get; set; } = [];
}
