namespace ChurchManager.Api.Models.Settings;

public class Devise
{
    public int DeviseId { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Monnaie { get; set; }
    public string? MonnaieLettre { get; set; }
    public string? Code { get; set; }
    public string? CodeIso { get; set; }
    public decimal? DollarTx { get; set; }
    public decimal? EuroTx { get; set; }
    public decimal? Fcfatx { get; set; }
    public string? Image { get; set; }
    public bool IsDeleted { get; set; }
}
