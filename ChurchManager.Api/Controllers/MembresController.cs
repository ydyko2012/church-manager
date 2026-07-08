using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/membres")]
public class MembresController(ChurchManagerContext context) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Membre>>> GetAll()
    {
        var membres = await context.Membres
            .Include(m => m.Personne)
            .Include(m => m.OrganisationPrincipale)
            .Include(m => m.MembreOrganisations)
            .OrderByDescending(m => m.DateCreated)
            .ToListAsync();

        return Ok(membres);
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Membre>> GetById(int id)
    {
        var membre = await context.Membres
            .Include(m => m.Personne)
            .Include(m => m.OrganisationPrincipale)
            .Include(m => m.MembreOrganisations)
            .FirstOrDefaultAsync(m => m.MembreId == id);
        return membre is null ? NotFound() : Ok(membre);
    }

    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost]
    public async Task<ActionResult<Membre>> Create([FromBody] Membre membre)
    {
        var personneExists = await context.Personnes.AnyAsync(p => p.PersonneId == membre.PersonneId);
        if (!personneExists)
        {
            return BadRequest(new { message = "La personne associée n'existe pas." });
        }

        if (membre.OrganisationId.HasValue)
        {
            var organisationExists = await context.Organisations.AnyAsync(o => o.OrganisationId == membre.OrganisationId.Value);
            if (!organisationExists)
            {
                return BadRequest(new { message = "L'organisation principale n'existe pas." });
            }
        }

        membre.DateCreated = DateTime.UtcNow;
        context.Membres.Add(membre);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = membre.MembreId }, membre);
    }

    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Membre payload)
    {
        var membre = await context.Membres.FindAsync(id);
        if (membre is null)
        {
            return NotFound();
        }

        membre.StatutId = payload.StatutId;
        membre.OrganisationId = payload.OrganisationId;
        membre.Identifiant = payload.Identifiant;
        membre.Matricule = payload.Matricule;
        membre.Code = payload.Code;
        membre.DateEntree = payload.DateEntree;
        membre.DateSuspension = payload.DateSuspension;
        membre.DateFin = payload.DateFin;
        membre.EstActif = payload.EstActif;
        membre.Questionnaire = payload.Questionnaire;
        membre.DateModified = DateTime.UtcNow;
        membre.IsDeleted = payload.IsDeleted;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.CanDelete)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var membre = await context.Membres.FindAsync(id);
        if (membre is null)
        {
            return NotFound();
        }

        membre.EstActif = false;
        membre.IsDeleted = 1;
        membre.DateModified = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return NoContent();
    }
}
