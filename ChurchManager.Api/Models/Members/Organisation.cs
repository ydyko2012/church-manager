using ChurchManager.Api.Models.Core;

namespace ChurchManager.Api.Models.Members;

/// <summary>
/// Organisation model representing church organizations, departments, ministries, etc.
/// Supports hierarchical organization structures with parent-child relationships
/// </summary>
public class Organisation
{
    public int OrganisationId { get; set; }
    
    // Identifiers & Names
    public string Identifiant { get; set; } = string.Empty; // Unique identifier (e.g., "ORG-001")
    public string Code { get; set; } = string.Empty; // Organization code (unique)
    public string Libelle { get; set; } = string.Empty; // Organization name
    public string? NomCourant { get; set; } // Common/short name
    public string? RaisonSociale { get; set; } // Legal name
    public string? Sigle { get; set; } // Acronym (e.g., EEBI)
    
    // Type & Hierarchy
    public int? TypeOrganisationId { get; set; } // FK to TypeOrganisation
    public int? OrganisationSourceId { get; set; } // FK to parent organization (self-referencing)
    public string? IdentifiantEglise { get; set; } // Link to mother church
    
    // Contact Information - Phase 2 Addition
    public string? TelephonePrincipal { get; set; }
    public string? TelephoneSecondaire { get; set; }
    public string? EmailPrincipal { get; set; }
    public string? EmailSecondaire { get; set; }
    public string? SiteWeb { get; set; }
    
    // Address Information - Phase 2 Addition
    public string? AdressePostale { get; set; }
    public string? Quartier { get; set; }
    public string? AutreAdresse { get; set; }
    public string? LocalisationMap { get; set; } // GPS coordinates
    
    // Administrative
    public DateTime? DateEtablissement { get; set; } // Establishment date
    public string? NumeroRegistre { get; set; } // Registration number
    
    // General info
    public string? Description { get; set; }
    
    // Audit
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    
    // Navigation Properties
    public TypeOrganisation? TypeOrganisationNav { get; set; } // Reference to organisation type
    public Organisation? OrganisationSource { get; set; } // Parent organization
    public ICollection<Organisation> OrganisationsEnfants { get; set; } = new List<Organisation>(); // Child organizations
    public ICollection<MembreOrganisation> MembreOrganisations { get; set; } = new List<MembreOrganisation>();
}
