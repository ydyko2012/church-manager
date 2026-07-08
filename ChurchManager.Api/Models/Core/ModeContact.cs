namespace ChurchManager.Api.Models.Core;

public class ModeContact
{
    public int ModeContactId { get; set; }
    public int PersonneId { get; set; }
    
    // Contacts principaux
    public string? TelephonePrincipal { get; set; }
    public string? TelephoneSecondaire { get; set; }
    public string? EmailProfessionnel { get; set; }
    public string? EmailPersonnel { get; set; }
    
    // Fax
    public string? FaxBureau { get; set; }
    public string? FaxDomicile { get; set; }
    
    // Web et localisation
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
    
    // Audit
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateModified { get; set; }
    public int? UserId { get; set; }
    public int? UserIdModified { get; set; }
    public int IsDeleted { get; set; }
    
    // Relations
    public Personne? Personne { get; set; }
}
