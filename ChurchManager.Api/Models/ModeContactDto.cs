using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

/// <summary>
/// DTO pour créer/modifier un ModeContact avec tous les contacts et réseaux sociaux
/// </summary>
public class CreateUpdateModeContactDto
{
    [Required]
    public int PersonneId { get; set; }
    
    // Contacts principaux
    [Phone]
    public string? TelephonePrincipal { get; set; }
    
    [Phone]
    public string? TelephoneSecondaire { get; set; }
    
    [EmailAddress]
    public string? EmailProfessionnel { get; set; }
    
    [EmailAddress]
    public string? EmailPersonnel { get; set; }
    
    // Fax
    public string? FaxBureau { get; set; }
    public string? FaxDomicile { get; set; }
    
    // Web et localisation
    [Url]
    public string? SiteWeb { get; set; }
    
    public string? AdressePostale { get; set; }
    public string? Quartier { get; set; }
    public string? AutreAdresse { get; set; }
    public string? LocalisationMap { get; set; }
    
    // Réseaux sociaux
    public string? Facebook { get; set; }
    public string? LinkedIn { get; set; }
    public string? WhatsApp { get; set; }
    public string? Instagram { get; set; }
    public string? Twitter { get; set; }
    public string? TikTok { get; set; }
}

/// <summary>
/// DTO pour retourner les infos d'un ModeContact
/// </summary>
public class ModeContactDto
{
    public int ModeContactId { get; set; }
    public int PersonneId { get; set; }
    
    public string? TelephonePrincipal { get; set; }
    public string? TelephoneSecondaire { get; set; }
    public string? EmailProfessionnel { get; set; }
    public string? EmailPersonnel { get; set; }
    
    public string? FaxBureau { get; set; }
    public string? FaxDomicile { get; set; }
    
    public string? SiteWeb { get; set; }
    public string? AdressePostale { get; set; }
    public string? Quartier { get; set; }
    public string? AutreAdresse { get; set; }
    public string? LocalisationMap { get; set; }
    
    public string? Facebook { get; set; }
    public string? LinkedIn { get; set; }
    public string? WhatsApp { get; set; }
    public string? Instagram { get; set; }
    public string? Twitter { get; set; }
    public string? TikTok { get; set; }
}
