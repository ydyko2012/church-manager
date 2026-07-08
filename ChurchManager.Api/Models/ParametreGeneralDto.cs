using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models
{
    /// <summary>
    /// DTO pour créer/modifier un paramètre général
    /// </summary>
    public class CreateUpdateParametreGeneralDto
    {
        [Required(ErrorMessage = "Code est requis")]
        [StringLength(100)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Libellé est requis")]
        [StringLength(255)]
        public string Libelle { get; set; }

        [StringLength(2000)]
        public string Valeur { get; set; }

        [StringLength(50)]
        public string TypeDonnee { get; set; } = "String";

        [StringLength(50)]
        public string Categorie { get; set; } = "Application";

        public int OrdreAffichage { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(2000)]
        public string ValeurParDefaut { get; set; }

        [StringLength(500)]
        public string ConstraintesValidation { get; set; }

        [StringLength(1000)]
        public string OptionsPossibles { get; set; }

        public bool EstModifiable { get; set; } = true;

        public bool EstRequis { get; set; } = false;

        public bool EstSensible { get; set; } = false;

        public bool EstActif { get; set; } = true;

        public int? CreatedByUtilisateurId { get; set; }

        public int? ModifiedByUtilisateurId { get; set; }

        [StringLength(500)]
        public string Remarques { get; set; }
    }

    /// <summary>
    /// DTO pour retourner les données d'un paramètre général
    /// </summary>
    public class ParametreGeneralDto
    {
        public int ParametreGeneralId { get; set; }

        public string Code { get; set; }

        public string Libelle { get; set; }

        public string Valeur { get; set; }

        public string TypeDonnee { get; set; }

        public string Categorie { get; set; }

        public int OrdreAffichage { get; set; }

        public string Description { get; set; }

        public string ValeurParDefaut { get; set; }

        public string ConstraintesValidation { get; set; }

        public string OptionsPossibles { get; set; }

        public bool EstModifiable { get; set; }

        public bool EstRequis { get; set; }

        public bool EstSensible { get; set; }

        public bool EstActif { get; set; }

        public DateTime DateCreation { get; set; }

        public DateTime? DateModification { get; set; }

        public int? CreatedByUtilisateurId { get; set; }

        public int? ModifiedByUtilisateurId { get; set; }

        public string Remarques { get; set; }
    }

    /// <summary>
    /// DTO pour filtrer les paramètres généraux
    /// </summary>
    public class FindParametreGeneralDto
    {
        public string Code { get; set; }

        public string Libelle { get; set; }

        public string Categorie { get; set; }

        public bool? EstActif { get; set; }

        public int Skip { get; set; } = 0;

        public int Take { get; set; } = 50;
    }

    /// <summary>
    /// DTO pour modifier uniquement la valeur d'un paramètre
    /// </summary>
    public class UpdateParametreValeurDto
    {
        [Required(ErrorMessage = "Valeur est requise")]
        [StringLength(2000)]
        public string Valeur { get; set; }

        [StringLength(500)]
        public string Remarques { get; set; }

        public int? ModifiedByUtilisateurId { get; set; }
    }

    /// <summary>
    /// DTO de réponse groupée par catégorie
    /// </summary>
    public class ParametreGeneralCategorieDto
    {
        public string Categorie { get; set; }

        public List<ParametreGeneralDto> Parametres { get; set; } = new();
    }
}
