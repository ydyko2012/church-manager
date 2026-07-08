using System.ComponentModel.DataAnnotations;

namespace ChurchManager.Api.Models;

public class CreateUpdateEvenementDto
{
    [Required(ErrorMessage = "Code requis")]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Titre requis")]
    [StringLength(254)]
    public string Titre { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime DateEvenement { get; set; }

    public TimeSpan? HeureDebut { get; set; }

    public TimeSpan? HeureFin { get; set; }

    [StringLength(254)]
    public string? Lieu { get; set; }

    [StringLength(500)]
    public string? AdresseComplete { get; set; }

    [StringLength(100)]
    public string? Ville { get; set; }

    [StringLength(10)]
    public string? CodePostal { get; set; }

    [StringLength(500)]
    public string? LocalisationMap { get; set; }

    [Required]
    public int TypeEvenementId { get; set; }

    public int? OrganisationId { get; set; }

    public string? StatutEvenement { get; set; }

    public int? CapaciteMaximum { get; set; }

    public bool EstPublic { get; set; } = true;

    public bool EstVirtuel { get; set; } = false;

    [StringLength(500)]
    public string? LienVirtuel { get; set; }

    public int IsDeleted { get; set; } = 0;
}

public class EvenementDto
{
    public int EvenementId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Titre { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime DateEvenement { get; set; }

    public TimeSpan? HeureDebut { get; set; }

    public TimeSpan? HeureFin { get; set; }

    public string? Lieu { get; set; }

    public string? AdresseComplete { get; set; }

    public string? Ville { get; set; }

    public string? CodePostal { get; set; }

    public string? LocalisationMap { get; set; }

    public int? TypeEvenementId { get; set; }

    public string? TypeEvenementLibelle { get; set; }

    public int? OrganisationId { get; set; }

    public string? OrganisationLibelle { get; set; }

    public string? StatutEvenement { get; set; }

    public int? CapaciteMaximum { get; set; }

    public bool EstPublic { get; set; }

    public bool EstVirtuel { get; set; }

    public string? LienVirtuel { get; set; }

    public int NombreParticipantsConfirmes { get; set; }

    public int NombreParticipantsPresents { get; set; }

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set;}

    public int IsDeleted { get; set; }
}

public class FindEvenementDto
{
    public string? Code { get; set; }

    public string? Titre { get; set; }

    public DateTime? DateMin { get; set; }

    public DateTime? DateMax { get; set; }

    public int? TypeEvenementId { get; set; }

    public int? OrganisationId { get; set; }

    public string? StatutEvenement { get; set; }

    public bool? EstPublic { get; set; }

    public int Skip { get; set; } = 0;

    public int Take { get; set; } = 50;
}

public class EvenementParticipantDto
{
    public int EvenementParticipantId { get; set; }

    public int EvenementId { get; set; }

    public int? MembreId { get; set; }

    public int? PersonneId { get; set; }

    public string? StatutParticipation { get; set; }

    public bool EstPresent { get; set; }

    public DateTime? DateArrivee { get; set; }

    public DateTime? DateDepart { get; set; }

    public string? Remarques { get; set; }

    public int? NombreAccompagnants { get; set; }

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }
}

public class CreateUpdateEvenementParticipantDto
{
    public int? MembreId { get; set; }

    public int? PersonneId { get; set; }

    [StringLength(50)]
    public string? StatutParticipation { get; set; }

    public bool? EstPresent { get; set; }

    public DateTime? DateArrivee { get; set; }

    public DateTime? DateDepart { get; set; }

    [StringLength(500)]
    public string? Remarques { get; set; }

    public int? NombreAccompagnants { get; set; }
}
