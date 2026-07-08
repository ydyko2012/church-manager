using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/organisations")]
public class OrganisationsController(ChurchManagerContext context) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Organisation>>> GetAll()
    {
        var items = await context.Organisations
            .Include(o => o.MembreOrganisations)
            .ToListAsync();
        return Ok(items);
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Organisation>> GetById(int id)
    {
        var item = await context.Organisations
            .Include(o => o.MembreOrganisations)
            .FirstOrDefaultAsync(o => o.OrganisationId == id);

        return item is null ? NotFound() : Ok(item);
    }

    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost]
    public async Task<ActionResult<Organisation>> Create([FromBody] Organisation payload)
    {
        if (payload.MembreOrganisations.Count > 0)
        {
            return BadRequest(new
            {
                message = "Ne passez pas de membres imbriqués lors de la création d'une organisation. Utilisez l'endpoint d'affectation /api/organisations/{organisationId}/membres/{membreId}."
            });
        }

        var organisation = new Organisation
        {
            Libelle = payload.Libelle,
            Code = payload.Code,
            TypeOrganisationId = payload.TypeOrganisationId,
            Description = payload.Description,
            IsDeleted = payload.IsDeleted
        };

        context.Organisations.Add(organisation);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = organisation.OrganisationId }, organisation);
    }

    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Organisation payload)
    {
        if (payload.MembreOrganisations.Count > 0)
        {
            return BadRequest(new
            {
                message = "Ne passez pas de membres imbriqués dans la mise à jour d'organisation. Utilisez l'endpoint d'affectation dédié."
            });
        }

        var item = await context.Organisations.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Libelle = payload.Libelle;
        item.Code = payload.Code;
        item.TypeOrganisationId = payload.TypeOrganisationId;
        item.Description = payload.Description;
        item.IsDeleted = payload.IsDeleted;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost("membres/assigner")]
    public async Task<IActionResult> AssignerMembre([FromBody] AssignerMembreRequest request)
    {
        if (request == null || request.OrganisationId <= 0 || request.MembreId <= 0)
        {
            return BadRequest(new { message = "OrganisationId et MembreId doivent être des nombres positifs." });
        }

        var organisationExists = await context.Organisations.AnyAsync(o => o.OrganisationId == request.OrganisationId);
        var membreExists = await context.Membres.AnyAsync(m => m.MembreId == request.MembreId);

        if (!organisationExists || !membreExists)
        {
            return NotFound(new { message = "Membre ou organisation introuvable." });
        }

        var alreadyLinked = await context.MembreOrganisations
            .AnyAsync(x => x.MembreId == request.MembreId && x.OrganisationId == request.OrganisationId);
        if (alreadyLinked)
        {
            return Conflict(new { message = "Le membre est déjà affecté à cette organisation." });
        }

        context.MembreOrganisations.Add(new MembreOrganisation
        {
            MembreId = request.MembreId,
            OrganisationId = request.OrganisationId
        });
        await context.SaveChangesAsync();

        return NoContent();
    }
}
