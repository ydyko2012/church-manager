using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

/// <summary>
/// DTO pour créer/modifier une Personne Physique avec ses détails complets
/// </summary>
public class CreateUpdatePersonnePhysiqueDto
{
    [Required]
    public string Nom { get; set; } = string.Empty;
    
    [Required]
    public string Prenom { get; set; } = string.Empty;
    
    public string? NomCourant { get; set; }
    public string? NomJeuneFille { get; set; }
    public string? Civilite { get; set; }
    
    public byte[]? Photo { get; set; }
    public string? Image { get; set; }
    
    public int? SexeId { get; set; }
    
    [Required]
    public DateTime DateNaissance { get; set; }
    
    public string? LieuNaissance { get; set; }
    public int? LieuNaissanceId { get; set; }
    public int? NationaliteId { get; set; }
    public int? GroupeSanguinId { get; set; }
    public int? ReligionId { get; set; }
    public int? ProfessionId { get; set; }
    public int? SituationMatrimonialeId { get; set; }
    
    public bool Gaucher { get; set; }
    public bool Handicap { get; set; }
}

/// <summary>
/// DTO pour retourner les infos d'une Personne Physique
/// </summary>
public class PersonnePhysiqueDto
{
    public int PersonneId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? NomCourant { get; set; }
    public string? Civilite { get; set; }
    public DateTime DateNaissance { get; set; }
    public string? LieuNaissance { get; set; }
    public string? Image { get; set; }
    public int? SexeId { get; set; }
    public int? SituationMatrimonialeId { get; set; }
    public int? ProfessionId { get; set; }
    public string? SexeLibelle { get; set; }
    public string? SituationMatrimonialeLibelle { get; set; }
    public string? ProfessionLibelle { get; set; }
}
