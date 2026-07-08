using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models;
using ChurchManager.Api.Models.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ParametresGenerauxController(ChurchManagerContext context, ILogger<ParametresGenerauxController> logger) : ControllerBase
{
    /// <summary>
    /// Récupère tous les paramètres généraux avec pagination et filtrage
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ParametreGeneralDto>>> GetAll([FromQuery] FindParametreGeneralDto filter)
    {
        try
        {
            if (filter.Skip < 0) filter.Skip = 0;
            if (filter.Take <= 0 || filter.Take > 100) filter.Take = 50;

            var query = context.ParametresGeneraux
                .Where(p => !p.IsDeleted)
                .AsQueryable();

            // Filtres optionnels
            if (!string.IsNullOrEmpty(filter.Code))
                query = query.Where(p => p.Code.Contains(filter.Code));

            if (!string.IsNullOrEmpty(filter.Libelle))
                query = query.Where(p => p.Libelle.Contains(filter.Libelle));

            if (!string.IsNullOrEmpty(filter.Categorie))
                query = query.Where(p => p.Categorie == filter.Categorie);

            if (filter.EstActif.HasValue)
                query = query.Where(p => p.EstActif == filter.EstActif.Value);

            var parametres = await query
                .OrderBy(p => p.Categorie)
                .ThenBy(p => p.OrdreAffichage)
                .Skip(filter.Skip)
                .Take(filter.Take)
                .ToListAsync();

            var dtos = parametres.Select(MapToDto).ToList();
            return Ok(dtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la récupération des paramètres");
            return BadRequest(new { message = "Erreur lors de la récupération des paramètres" });
        }
    }

    /// <summary>
    /// Récupère tous les paramètres groupés par catégorie
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("par-categorie")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<ParametreGeneralCategorieDto>>> GetParCategorie()
    {
        try
        {
            var parametres = await context.ParametresGeneraux
                .Where(p => !p.IsDeleted && p.EstActif)
                .OrderBy(p => p.Categorie)
                .ThenBy(p => p.OrdreAffichage)
                .ToListAsync();

            var groupes = parametres
                .GroupBy(p => p.Categorie)
                .Select(g => new ParametreGeneralCategorieDto
                {
                    Categorie = g.Key,
                    Parametres = g.Select(MapToDto).ToList()
                })
                .ToList();

            return Ok(groupes);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la récupération par catégorie");
            return BadRequest(new { message = "Erreur lors de la récupération par catégorie" });
        }
    }

    /// <summary>
    /// Récupère un paramètre par son ID
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParametreGeneralDto>> GetById(int id)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.ParametreGeneralId == id && !p.IsDeleted);

            if (parametre == null)
                return NotFound(new { message = "Paramètre non trouvé" });

            return Ok(MapToDto(parametre));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la récupération du paramètre {id}", id);
            return BadRequest(new { message = "Erreur lors de la récupération" });
        }
    }

    /// <summary>
    /// Récupère un paramètre par son code (accès public pour certains)
    /// </summary>
    [AllowAnonymous]
    [HttpGet("par-code/{code}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParametreGeneralDto>> GetParCode(string code)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.Code == code && !p.IsDeleted && p.EstActif);

            if (parametre == null)
                return NotFound(new { message = $"Paramètre '{code}' non trouvé" });

            // Masquer la valeur si sensible et utilisateur non authentifié
            var dto = MapToDto(parametre);
            if (parametre.EstSensible && User.Identity?.IsAuthenticated != true)
                dto.Valeur = "***MASQUE***";

            return Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la récupération du paramètre {code}", code);
            return BadRequest(new { message = "Erreur lors de la récupération" });
        }
    }

    /// <summary>
    /// Crée un nouveau paramètre général
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ParametreGeneralDto>> Create(CreateUpdateParametreGeneralDto dto)
    {
        try
        {
            // Vérifier l'unicité du code
            var exists = await context.ParametresGeneraux
                .AnyAsync(p => p.Code == dto.Code && !p.IsDeleted);

            if (exists)
                return BadRequest(new { message = $"Un paramètre avec le code '{dto.Code}' existe déjà" });

            var parametre = new ParametreGeneral
            {
                Code = dto.Code,
                Libelle = dto.Libelle,
                Valeur = dto.Valeur,
                TypeDonnee = dto.TypeDonnee ?? "String",
                Categorie = dto.Categorie ?? "Application",
                OrdreAffichage = dto.OrdreAffichage,
                Description = dto.Description,
                ValeurParDefaut = dto.ValeurParDefaut,
                ConstraintesValidation = dto.ConstraintesValidation,
                OptionsPossibles = dto.OptionsPossibles,
                EstModifiable = dto.EstModifiable,
                EstRequis = dto.EstRequis,
                EstSensible = dto.EstSensible,
                EstActif = dto.EstActif,
                CreatedByUtilisateurId = dto.CreatedByUtilisateurId,
                ModifiedByUtilisateurId = dto.ModifiedByUtilisateurId,
                Remarques = dto.Remarques,
                DateCreation = DateTime.UtcNow,
                DateCreated = DateTime.UtcNow
            };

            context.ParametresGeneraux.Add(parametre);
            await context.SaveChangesAsync();

            logger.LogInformation("Paramètre créé: {code}", dto.Code);
            return CreatedAtAction(nameof(GetById), new { id = parametre.ParametreGeneralId }, MapToDto(parametre));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la création du paramètre");
            return BadRequest(new { message = "Erreur lors de la création du paramètre" });
        }
    }

    /// <summary>
    /// Modifie un paramètre général existant
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ParametreGeneralDto>> Update(int id, CreateUpdateParametreGeneralDto dto)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.ParametreGeneralId == id && !p.IsDeleted);

            if (parametre == null)
                return NotFound(new { message = "Paramètre non trouvé" });

            // Vérifier l'unicité du code si modifié
            if (parametre.Code != dto.Code)
            {
                var codeExists = await context.ParametresGeneraux
                    .AnyAsync(p => p.Code == dto.Code && !p.IsDeleted && p.ParametreGeneralId != id);

                if (codeExists)
                    return BadRequest(new { message = $"Un paramètre avec le code '{dto.Code}' existe déjà" });

                parametre.Code = dto.Code;
            }

            parametre.Libelle = dto.Libelle;
            parametre.Valeur = dto.Valeur;
            parametre.TypeDonnee = dto.TypeDonnee ?? parametre.TypeDonnee;
            parametre.Categorie = dto.Categorie ?? parametre.Categorie;
            parametre.OrdreAffichage = dto.OrdreAffichage;
            parametre.Description = dto.Description;
            parametre.ValeurParDefaut = dto.ValeurParDefaut;
            parametre.ConstraintesValidation = dto.ConstraintesValidation;
            parametre.OptionsPossibles = dto.OptionsPossibles;
            parametre.EstModifiable = dto.EstModifiable;
            parametre.EstRequis = dto.EstRequis;
            parametre.EstSensible = dto.EstSensible;
            parametre.EstActif = dto.EstActif;
            parametre.ModifiedByUtilisateurId = dto.ModifiedByUtilisateurId;
            parametre.Remarques = dto.Remarques;
            parametre.DateModification = DateTime.UtcNow;
            parametre.DateModified = DateTime.UtcNow;

            context.ParametresGeneraux.Update(parametre);
            await context.SaveChangesAsync();

            logger.LogInformation("Paramètre modifié: {id}", id);
            return Ok(MapToDto(parametre));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la modification du paramètre {id}", id);
            return BadRequest(new { message = "Erreur lors de la modification du paramètre" });
        }
    }

    /// <summary>
    /// Modifie uniquement la valeur d'un paramètre
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPatch("{id}/valeur")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParametreGeneralDto>> UpdateValeur(int id, UpdateParametreValeurDto dto)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.ParametreGeneralId == id && !p.IsDeleted);

            if (parametre == null)
                return NotFound(new { message = "Paramètre non trouvé" });

            if (!parametre.EstModifiable)
                return BadRequest(new { message = "Ce paramètre n'est pas modifiable" });

            parametre.Valeur = dto.Valeur;
            parametre.ModifiedByUtilisateurId = dto.ModifiedByUtilisateurId;
            parametre.Remarques = dto.Remarques;
            parametre.DateModification = DateTime.UtcNow;
            parametre.DateModified = DateTime.UtcNow;

            context.ParametresGeneraux.Update(parametre);
            await context.SaveChangesAsync();

            logger.LogInformation("Valeur du paramètre modifiée: {id}", id);
            return Ok(MapToDto(parametre));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la modification de la valeur {id}", id);
            return BadRequest(new { message = "Erreur lors de la modification" });
        }
    }

    /// <summary>
    /// Supprime un paramètre (soft-delete)
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanDelete)]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.ParametreGeneralId == id && !p.IsDeleted);

            if (parametre == null)
                return NotFound(new { message = "Paramètre non trouvé" });

            parametre.IsDeleted = true;
            parametre.DateModification = DateTime.UtcNow;
            parametre.DateModified = DateTime.UtcNow;

            context.ParametresGeneraux.Update(parametre);
            await context.SaveChangesAsync();

            logger.LogInformation("Paramètre supprimé: {id}", id);
            return Ok(new { message = "Paramètre supprimé avec succès" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la suppression du paramètre {id}", id);
            return BadRequest(new { message = "Erreur lors de la suppression" });
        }
    }

    /// <summary>
    /// Récupère les catégories disponibles
    /// </summary>
    [AllowAnonymous]
    [HttpGet("categories/liste")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        try
        {
            var categories = await context.ParametresGeneraux
                .Where(p => !p.IsDeleted)
                .Select(p => p.Categorie)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return Ok(categories);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la récupération des catégories");
            return BadRequest(new { message = "Erreur lors de la récupération des catégories" });
        }
    }

    /// <summary>
    /// Réinitialise un paramètre à sa valeur par défaut
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPost("{id}/reinitialiser")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ParametreGeneralDto>> Reinitialiser(int id)
    {
        try
        {
            var parametre = await context.ParametresGeneraux
                .FirstOrDefaultAsync(p => p.ParametreGeneralId == id && !p.IsDeleted);

            if (parametre == null)
                return NotFound(new { message = "Paramètre non trouvé" });

            parametre.Valeur = parametre.ValeurParDefaut;
            parametre.DateModification = DateTime.UtcNow;
            parametre.DateModified = DateTime.UtcNow;

            context.ParametresGeneraux.Update(parametre);
            await context.SaveChangesAsync();

            logger.LogInformation("Paramètre réinitialisé: {id}", id);
            return Ok(MapToDto(parametre));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la réinitialisation du paramètre {id}", id);
            return BadRequest(new { message = "Erreur lors de la réinitialisation" });
        }
    }

    /// <summary>
    /// Endpoint legacy pour récupérer les devises
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("devises")]
    public async Task<ActionResult<IEnumerable<Devise>>> GetDevises()
    {
        return Ok(await context.Devises.OrderBy(d => d.Nom).ToListAsync());
    }

    /// <summary>
    /// Endpoint legacy pour créer une devise
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost("devises")]
    public async Task<ActionResult<Devise>> CreateDevise([FromBody] Devise devise)
    {
        context.Devises.Add(devise);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDevises), new { id = devise.DeviseId }, devise);
    }

    /// <summary>
    /// Endpoint legacy pour récupérer les catégories socioprofessionnelles
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("categories-socioprofessionnelles")]
    public async Task<ActionResult<IEnumerable<CategorieSocioProfessionnelle>>> GetCategoriesSocioPro()
    {
        return Ok(await context.CategoriesSocioProfessionnelles.OrderBy(c => c.Libelle).ToListAsync());
    }

    /// <summary>
    /// Endpoint legacy pour créer une catégorie socioprofessionnelle
    /// </summary>
    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost("categories-socioprofessionnelles")]
    public async Task<ActionResult<CategorieSocioProfessionnelle>> CreateCategorieSocioPro(
        [FromBody] CategorieSocioProfessionnelle categorie)
    {
        context.CategoriesSocioProfessionnelles.Add(categorie);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategoriesSocioPro), new { id = categorie.CategorieSocioProfessionnelleId }, categorie);
    }

    private ParametreGeneralDto MapToDto(ParametreGeneral parametre)
    {
        return new ParametreGeneralDto
        {
            ParametreGeneralId = parametre.ParametreGeneralId,
            Code = parametre.Code,
            Libelle = parametre.Libelle,
            Valeur = parametre.Valeur,
            TypeDonnee = parametre.TypeDonnee,
            Categorie = parametre.Categorie,
            OrdreAffichage = parametre.OrdreAffichage,
            Description = parametre.Description,
            ValeurParDefaut = parametre.ValeurParDefaut,
            ConstraintesValidation = parametre.ConstraintesValidation,
            OptionsPossibles = parametre.OptionsPossibles,
            EstModifiable = parametre.EstModifiable,
            EstRequis = parametre.EstRequis,
            EstSensible = parametre.EstSensible,
            EstActif = parametre.EstActif,
            DateCreation = parametre.DateCreation,
            DateModification = parametre.DateModification,
            CreatedByUtilisateurId = parametre.CreatedByUtilisateurId,
            ModifiedByUtilisateurId = parametre.ModifiedByUtilisateurId,
            Remarques = parametre.Remarques
        };
    }
}
