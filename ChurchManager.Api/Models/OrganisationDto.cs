using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

/// <summary>
/// DTO for creating/updating organization
/// </summary>
public class CreateUpdateOrganisationDto
{
    [Required(ErrorMessage = "Code is required")]
    [StringLength(50, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(254, MinimumLength = 2)]
    public string Libelle { get; set; } = string.Empty;
    
    [StringLength(254)]
    public string? NomCourant { get; set; }
    
    [StringLength(254)]
    public string? RaisonSociale { get; set; }
    
    [StringLength(50)]
    public string? Sigle { get; set; }
    
    public int? TypeOrganisationId { get; set; }
    
    public int? OrganisationSourceId { get; set; } // Parent organization ID
    
    [StringLength(100)]
    public string? IdentifiantEglise { get; set; }
    
    [Phone]
    public string? TelephonePrincipal { get; set; }
    
    [Phone]
    public string? TelephoneSecondaire { get; set; }
    
    [EmailAddress]
    public string? EmailPrincipal { get; set; }
    
    [EmailAddress]
    public string? EmailSecondaire { get; set; }
    
    [Url]
    public string? SiteWeb { get; set; }
    
    [StringLength(500)]
    public string? AdressePostale { get; set; }
    
    [StringLength(254)]
    public string? Quartier { get; set; }
    
    [StringLength(500)]
    public string? AutreAdresse { get; set; }
    
    [StringLength(500)]
    public string? LocalisationMap { get; set; }
    
    public DateTime? DateEtablissement { get; set; }
    
    [StringLength(100)]
    public string? NumeroRegistre { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
}

/// <summary>
/// DTO for returning organization details
/// </summary>
public class OrganisationDto
{
    public int OrganisationId { get; set; }
    public string Identifiant { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Libelle { get; set; } = string.Empty;
    public string? NomCourant { get; set; }
    public string? RaisonSociale { get; set; }
    public string? Sigle { get; set; }
    
    public int? TypeOrganisationId { get; set; }
    public string? TypeOrganisationLibelle { get; set; } // Denormalized
    
    public int? OrganisationSourceId { get; set; }
    public string? OrganisationSourceLibelle { get; set; } // Parent org name
    
    public string? IdentifiantEglise { get; set; }
    
    public string? TelephonePrincipal { get; set; }
    public string? TelephoneSecondaire { get; set; }
    public string? EmailPrincipal { get; set; }
    public string? EmailSecondaire { get; set; }
    public string? SiteWeb { get; set; }
    
    public string? AdressePostale { get; set; }
    public string? Quartier { get; set; }
    public string? AutreAdresse { get; set; }
    public string? LocalisationMap { get; set; }
    
    public DateTime? DateEtablissement { get; set; }
    public string? NumeroRegistre { get; set; }
    public string? Description { get; set; }
    
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
    
    public int MembresCount { get; set; }
    public int EvenementCount { get; set; }
    public int ChildOrganisationsCount { get; set; }
}

/// <summary>
/// DTO for searching organizations
/// </summary>
public class FindOrganisationDto
{
    [StringLength(100)]
    public string? SearchTerm { get; set; } // Search in Libelle, Code, NomCourant
    
    public int? TypeOrganisationId { get; set; }
    
    public int? OrganisationSourceId { get; set; } // Filter by parent
    
    public bool? IncludeDeleted { get; set; } = false;
    
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
