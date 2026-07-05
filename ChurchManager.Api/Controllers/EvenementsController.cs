using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChurchManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/evenements")]
public class EvenementsController(ChurchManagerContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Evenement>>> GetAll()
    {
        var events = await context.Evenements
            .Include(e => e.Participants)
            .OrderBy(e => e.DateDebut)
            .ToListAsync();
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Evenement>> GetById(int id)
    {
        var item = await context.Evenements
            .Include(e => e.Participants)
            .FirstOrDefaultAsync(e => e.EvenementId == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Evenement>> Create([FromBody] Evenement evenement)
    {
        context.Evenements.Add(evenement);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = evenement.EvenementId }, evenement);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Evenement payload)
    {
        var item = await context.Evenements.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.TypeEvenementId = payload.TypeEvenementId;
        item.Titre = payload.Titre;
        item.Description = payload.Description;
        item.Lieu = payload.Lieu;
        item.DateDebut = payload.DateDebut;
        item.DateFin = payload.DateFin;
        item.IsDeleted = payload.IsDeleted;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id:int}/participants")]
    public async Task<IActionResult> AddParticipant(int id, [FromBody] EvenementParticipant participant)
    {
        var evenementExists = await context.Evenements.AnyAsync(e => e.EvenementId == id);
        if (!evenementExists)
        {
            return NotFound(new { message = "Evènement introuvable." });
        }

        participant.EvenementId = id;
        participant.DateInscription = DateTime.UtcNow;
        context.EvenementParticipants.Add(participant);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
