namespace ChurchManager.Api.Models.Settings;

public class CategorieSocioProfessionnelle
{
    public int CategorieSocioProfessionnelleId { get; set; }
    public string? Identifiant { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Taux { get; set; }
    public int IsDeleted { get; set; }
}
