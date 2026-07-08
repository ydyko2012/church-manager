using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models.Settings;

/// <summary>
/// Paramètres généraux configurables de l'application - Phase 4
/// </summary>
public class ParametreGeneral
{
    [Key]
    public int ParametreGeneralId { get; set; }

    /// <summary>
    /// Code unique du paramètre (ex: "APP_NAME", "EMAIL_SMTP_HOST")
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Ancienne clé (legacy) - remplacée par Code
    /// </summary>
    [StringLength(100)]
    public string? Cle { get; set; } = string.Empty;

    /// <summary>
    /// Libellé descriptif (ex: "Nom de l'Application")
    /// </summary>
    [Required]
    [StringLength(255)]
    public string Libelle { get; set; } = string.Empty;

    /// <summary>
    /// Valeur du paramètre
    /// </summary>
    [StringLength(2000)]
    public string Valeur { get; set; } = string.Empty;

    /// <summary>
    /// Type de données: String, Int, Boolean, DateTime, Decimal, Email, Url
    /// </summary>
    [Required]
    [StringLength(50)]
    public string TypeDonnee { get; set; } = "String";

    /// <summary>
    /// Catégorie du paramètre: Application, Email, SMS, Paie, Securite, Affichage
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Categorie { get; set; } = "Application";

    /// <summary>
    /// Ordre d'affichage dans l'interface
    /// </summary>
    public int OrdreAffichage { get; set; }

    /// <summary>
    /// Description détaillée du paramètre
    /// </summary>
    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Valeur par défaut si aucune valeur n'est définie
    /// </summary>
    [StringLength(2000)]
    public string? ValeurParDefaut { get; set; }

    /// <summary>
    /// Contrôles de validation (regex, min, max, etc.)
    /// </summary>
    [StringLength(500)]
    public string? ConstraintesValidation { get; set; }

    /// <summary>
    /// Options possibles pour les listes déroulantes
    /// Format: value1|label1;value2|label2
    /// </summary>
    [StringLength(1000)]
    public string? OptionsPossibles { get; set; }

    /// <summary>
    /// Indique si le paramètre peut être modifié par l'utilisateur
    /// </summary>
    public bool EstModifiable { get; set; } = true;

    /// <summary>
    /// Indique si le paramètre est requis
    /// </summary>
    public bool EstRequis { get; set; } = false;

    /// <summary>
    /// Indique si le paramètre est sensible (mot de passe, clé API)
    /// </summary>
    public bool EstSensible { get; set; } = false;

    /// <summary>
    /// Indique si le paramètre est actif
    /// </summary>
    public bool EstActif { get; set; } = true;

    /// <summary>
    /// Date de création du paramètre
    /// </summary>
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date de création (legacy)
    /// </summary>
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date de la dernière modification
    /// </summary>
    public DateTime? DateModification { get; set; }

    /// <summary>
    /// Date de modification (legacy)
    /// </summary>
    public DateTime? DateModified { get; set; }

    /// <summary>
    /// Utilisateur qui a créé le paramètre
    /// </summary>
    public int? CreatedByUtilisateurId { get; set; }

    /// <summary>
    /// Utilisateur qui a modifié le paramètre
    /// </summary>
    public int? ModifiedByUtilisateurId { get; set; }

    /// <summary>
    /// Note ou historique des modifications
    /// </summary>
    [StringLength(500)]
    public string? Remarques { get; set; }

    /// <summary>
    /// Drapeau logique pour suppression réversible
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}
