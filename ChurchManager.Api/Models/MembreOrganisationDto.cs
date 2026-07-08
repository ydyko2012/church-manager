using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

/// <summary>
/// DTO for creating/updating member-organization relationship
/// </summary>
public class CreateUpdateMembreOrganisationDto
{
    [Required]
    public int MembreId { get; set; }
    
    [Required]
    public int OrganisationId { get; set; }
    
    [StringLength(254)]
    public string? Fonction { get; set; } // Role in organization
    
    [StringLength(254)]
    public string? Titre { get; set; } // Title/Position
    
    public bool EstResponsable { get; set; }
    
    public bool EstActif { get; set; } = true;
    
    public DateTime? DateDebut { get; set; }
    
    public DateTime? DateFin { get; set; }
}

/// <summary>
/// DTO for returning member-organization relationship
/// </summary>
public class MembreOrganisationDto
{
    public int MembreOrganisationId { get; set; }
    
    public int MembreId { get; set; }
    public string? MembreIdentifiant { get; set; } // Denormalized
    public string? MembreNom { get; set; } // Denormalized
    
    public int OrganisationId { get; set; }
    public string? OrganisationLibelle { get; set; } // Denormalized
    public string? OrganisationCode { get; set; } // Denormalized
    
    public string? Fonction { get; set; }
    public string? Titre { get; set; }
    public bool EstResponsable { get; set; }
    public bool EstActif { get; set; }
    
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
}

/// <summary>
/// DTO for searching member-organization relationships
/// </summary>
public class FindMembreOrganisationDto
{
    public int? MembreId { get; set; }
    
    public int? OrganisationId { get; set; }
    
    [StringLength(100)]
    public string? SearchTerm { get; set; } // Search in Fonction, Titre
    
    public bool? EstResponsable { get; set; }
    
    public bool? EstActif { get; set; } = true;
    
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
