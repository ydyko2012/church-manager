using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

/// <summary>
/// DTO pour créer/modifier un Membre avec détails complets
/// </summary>
public class CreateUpdateMembreDto
{
    [Required]
    public int PersonneId { get; set; }
    
    [Required]
    public string Identifiant { get; set; } = string.Empty;
    
    public string? Matricule { get; set; }
    public string? Code { get; set; }
    
    public DateTime? DateEntree { get; set; }
    public DateTime? DateFin { get; set; }
    public DateTime? DateSuspension { get; set; }
    
    public DateTime? DateBaptemeEau { get; set; }
    public DateTime? DateBaptemeFeu { get; set; }
    
    public string? Fonction { get; set; }
    public int? ProfessionId { get; set; }
    public int? EstUnEnfant { get; set; }
    
    public bool EstActif { get; set; } = true;
    public int? StatutId { get; set; }
    public int? OrganisationId { get; set; }
}

/// <summary>
/// DTO pour retourner les infos d'un Membre
/// </summary>
public class MembreDto
{
    public int MembreId { get; set; }
    public int PersonneId { get; set; }
    public string Identifiant { get; set; } = string.Empty;
    public string? Matricule { get; set; }
    public string? Fonction { get; set; }
    
    public DateTime? DateEntree { get; set; }
    public DateTime? DateBaptemeEau { get; set; }
    public DateTime? DateBaptemeFeu { get; set; }
    
    public bool EstActif { get; set; }
    public int? EstUnEnfant { get; set; }
    
    // Infos de la personne
    public string? NomComplet { get; set; }
    public string? Civilite { get; set; }
    public string? Image { get; set; }
}

/// <summary>
/// DTO pour les recherches de membres
/// </summary>
public class FindMembreDto
{
    public string? IdentifiantEglise { get; set; }
    public string? IdentifiantMembre { get; set; }
    public string? Matricule { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
}
