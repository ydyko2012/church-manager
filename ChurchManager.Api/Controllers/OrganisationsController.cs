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
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Organisation>>> GetAll()
    {
        var items = await context.Organisations
            .Include(o => o.MembreOrganisations)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Organisation>> GetById(int id)
    {
        var item = await context.Organisations
            .Include(o => o.MembreOrganisations)
            .FirstOrDefaultAsync(o => o.OrganisationId == id);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Organisation>> Create([FromBody] Organisation organisation)
    {
        context.Organisations.Add(organisation);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = organisation.OrganisationId }, organisation);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Organisation payload)
    {
        var item = await context.Organisations.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Libelle = payload.Libelle;
        item.Code = payload.Code;
        item.TypeOrganisation = payload.TypeOrganisation;
        item.Description = payload.Description;
        item.IsDeleted = payload.IsDeleted;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{organisationId:int}/membres/{membreId:int}")]
    public async Task<IActionResult> AssignerMembre(int organisationId, int membreId)
    {
        var organisationExists = await context.Organisations.AnyAsync(o => o.OrganisationId == organisationId);
        var membreExists = await context.Membres.AnyAsync(m => m.MembreId == membreId);

        if (!organisationExists || !membreExists)
        {
            return NotFound(new { message = "Membre ou organisation introuvable." });
        }

        var alreadyLinked = await context.MembreOrganisations
            .AnyAsync(x => x.MembreId == membreId && x.OrganisationId == organisationId);
        if (alreadyLinked)
        {
            return Conflict(new { message = "Le membre est déjà affecté à cette organisation." });
        }

        context.MembreOrganisations.Add(new MembreOrganisation
        {
            MembreId = membreId,
            OrganisationId = organisationId
        });
        await context.SaveChangesAsync();

        return NoContent();
    }
}
