using ChurchManager.Api.Models.Members;

namespace ChurchManager.Api.Models.Core;

/// <summary>
/// Type of organisation (Church, Ministry, Department, etc.)
/// Used for classification and organizational management
/// </summary>
public class TypeOrganisation
{
    public int TypeOrganisationId { get; set; }
    public string Code { get; set; } = string.Empty; // EGLISE, MINISTERE, DEPARTEMENT, etc.
    public string Libelle { get; set; } = string.Empty; // Église, Ministère, Département, etc.
    public string? Description { get; set; }
    
    // Audit
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    
    // Navigation
    public ICollection<Organisation> Organisations { get; set; } = new List<Organisation>();
}
