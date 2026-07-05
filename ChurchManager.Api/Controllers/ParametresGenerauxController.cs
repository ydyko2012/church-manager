using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/parametres-generaux")]
public class ParametresGenerauxController(ChurchManagerContext context) : ControllerBase
{
    [HttpGet("devises")]
    public async Task<ActionResult<IEnumerable<Devise>>> GetDevises()
    {
        return Ok(await context.Devises.OrderBy(d => d.Nom).ToListAsync());
    }

    [HttpPost("devises")]
    public async Task<ActionResult<Devise>> CreateDevise([FromBody] Devise devise)
    {
        context.Devises.Add(devise);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDevises), new { id = devise.DeviseId }, devise);
    }

    [HttpGet("categories-socioprofessionnelles")]
    public async Task<ActionResult<IEnumerable<CategorieSocioProfessionnelle>>> GetCategoriesSocioPro()
    {
        return Ok(await context.CategoriesSocioProfessionnelles.OrderBy(c => c.Libelle).ToListAsync());
    }

    [HttpPost("categories-socioprofessionnelles")]
    public async Task<ActionResult<CategorieSocioProfessionnelle>> CreateCategorieSocioPro(
        [FromBody] CategorieSocioProfessionnelle categorie)
    {
        context.CategoriesSocioProfessionnelles.Add(categorie);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategoriesSocioPro), new { id = categorie.CategorieSocioProfessionnelleId }, categorie);
    }

    [HttpGet("parametres")]
    public async Task<ActionResult<IEnumerable<ParametreGeneral>>> GetParametres()
    {
        return Ok(await context.ParametresGeneraux.OrderBy(p => p.Cle).ToListAsync());
    }

    [HttpPost("parametres")]
    public async Task<ActionResult<ParametreGeneral>> CreateParametre([FromBody] ParametreGeneral parametre)
    {
        parametre.DateCreated = DateTime.UtcNow;
        context.ParametresGeneraux.Add(parametre);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetParametres), new { id = parametre.ParametreGeneralId }, parametre);
    }
}
