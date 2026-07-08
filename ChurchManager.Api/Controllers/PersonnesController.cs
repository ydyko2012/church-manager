using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/personnes")]
public class PersonnesController(ChurchManagerContext context) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Personne>>> GetAll()
    {
        var personnes = await context.Personnes
            .Include(p => p.PersonnePhysique)
            .Include(p => p.PersonneMorale)
            .OrderBy(p => p.NomCourant)
            .ToListAsync();

        return Ok(personnes);
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Personne>> GetById(int id)
    {
        var personne = await context.Personnes
            .Include(p => p.PersonnePhysique)
            .Include(p => p.PersonneMorale)
            .FirstOrDefaultAsync(p => p.PersonneId == id);

        return personne is null ? NotFound() : Ok(personne);
    }

    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost]
    public async Task<ActionResult<Personne>> Create([FromBody] Personne personne)
    {
        personne.DateCreated = DateTime.UtcNow;
        context.Personnes.Add(personne);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = personne.PersonneId }, personne);
    }

    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Personne payload)
    {
        var personne = await context.Personnes
            .Include(p => p.PersonnePhysique)
            .Include(p => p.PersonneMorale)
            .FirstOrDefaultAsync(p => p.PersonneId == id);

        if (personne is null)
        {
            return NotFound();
        }

        personne.Identifiant = payload.Identifiant;
        personne.NomCourant = payload.NomCourant;
        personne.Image = payload.Image;
        personne.TypePersonne = payload.TypePersonne;
        personne.SecteurActiviteId = payload.SecteurActiviteId;
        personne.DateModified = DateTime.UtcNow;
        personne.IsDeleted = payload.IsDeleted;

        if (payload.PersonnePhysique is not null)
        {
            if (personne.PersonnePhysique is null)
            {
                personne.PersonnePhysique = payload.PersonnePhysique;
                personne.PersonnePhysique.PersonneId = id;
            }
            else
            {
                context.Entry(personne.PersonnePhysique).CurrentValues.SetValues(payload.PersonnePhysique);
            }
        }

        if (payload.PersonneMorale is not null)
        {
            if (personne.PersonneMorale is null)
            {
                personne.PersonneMorale = payload.PersonneMorale;
                personne.PersonneMorale.PersonneId = id;
            }
            else
            {
                context.Entry(personne.PersonneMorale).CurrentValues.SetValues(payload.PersonneMorale);
            }
        }

        await context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.CanDelete)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var personne = await context.Personnes.FindAsync(id);
        if (personne is null)
        {
            return NotFound();
        }

        personne.IsDeleted = 1;
        personne.DateModified = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return NoContent();
    }
}
