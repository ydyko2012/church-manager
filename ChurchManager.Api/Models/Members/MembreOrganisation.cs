namespace ChurchManager.Api.Models.Members;

/// <summary>
/// Relationship between a member and an organization with role tracking
/// </summary>
public class MembreOrganisation
{
    public int MembreOrganisationId { get; set; }
    public int MembreId { get; set; }
    public int OrganisationId { get; set; }
    
    // Phase 2 - Role/Function tracking
    public string? Fonction { get; set; } // Role/Position in organization (e.g., "Pasteur", "Diacre", "Trésorier")
    public string? Titre { get; set; } // Title/Position
    public bool EstResponsable { get; set; } // Is responsible/leader
    public bool EstActif { get; set; } = true;
    
    public DateTime? DateDebut { get; set; } // Start date in organization
    public DateTime? DateFin { get; set; } // End date (if resigned/transferred)
    
    // Audit
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    
    // Navigation
    public Membre? Membre { get; set; }
    public Organisation? Organisation { get; set; }
}
