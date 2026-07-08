using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models;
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
    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EvenementDto>>> GetAll([FromQuery] int skip = 0, [FromQuery] int take = 50)
    {
        var events = await context.Evenements
            .Include(e => e.TypeEvenementNav)
            .Include(e => e.Participants)
            .OrderByDescending(e => e.DateEvenement)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return Ok(events.Select(MapToDto));
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EvenementDto>> GetById(int id)
    {
        var evt = await context.Evenements
            .Include(e => e.TypeEvenementNav)
            .Include(e => e.Participants)
            .FirstOrDefaultAsync(e => e.EvenementId == id);

        if (evt is null)
            return NotFound();

        return Ok(MapToDto(evt));
    }

    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost]
    public async Task<ActionResult<EvenementDto>> Create([FromBody] CreateUpdateEvenementDto payload)
    {
        var evt = new Evenement
        {
            Code = payload.Code,
            Titre = payload.Titre,
            Description = payload.Description,
            DateEvenement = payload.DateEvenement,
            HeureDebut = payload.HeureDebut,
            HeureFin = payload.HeureFin,
            Lieu = payload.Lieu,
            AdresseComplete = payload.AdresseComplete,
            Ville = payload.Ville,
            CodePostal = payload.CodePostal,
            LocalisationMap = payload.LocalisationMap,
            TypeEvenementId = payload.TypeEvenementId,
            OrganisationId = payload.OrganisationId,
            StatutEvenement = payload.StatutEvenement ?? "Planifié",
            CapaciteMaximum = payload.CapaciteMaximum ?? 0,
            EstPublic = payload.EstPublic,
            EstVirtuel = payload.EstVirtuel,
            LienVirtuel = payload.LienVirtuel,
            DateCreation = DateTime.UtcNow,
            IsDeleted = 0
        };

        context.Evenements.Add(evt);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = evt.EvenementId }, MapToDto(evt));
    }

    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateEvenementDto payload)
    {
        var evt = await context.Evenements.FindAsync(id);
        if (evt is null)
            return NotFound();

        evt.Code = payload.Code;
        evt.Titre = payload.Titre;
        evt.Description = payload.Description;
        evt.DateEvenement = payload.DateEvenement;
        evt.HeureDebut = payload.HeureDebut;
        evt.HeureFin = payload.HeureFin;
        evt.Lieu = payload.Lieu;
        evt.AdresseComplete = payload.AdresseComplete;
        evt.Ville = payload.Ville;
        evt.CodePostal = payload.CodePostal;
        evt.LocalisationMap = payload.LocalisationMap;
        evt.TypeEvenementId = payload.TypeEvenementId;
        evt.OrganisationId = payload.OrganisationId;
        evt.StatutEvenement = payload.StatutEvenement ?? evt.StatutEvenement;
        evt.CapaciteMaximum = payload.CapaciteMaximum ?? evt.CapaciteMaximum;
        evt.EstPublic = payload.EstPublic;
        evt.EstVirtuel = payload.EstVirtuel;
        evt.LienVirtuel = payload.LienVirtuel;
        evt.DateModification = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.CanDelete)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var evt = await context.Evenements.FindAsync(id);
        if (evt is null)
            return NotFound();

        context.Evenements.Remove(evt);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // Participant management
    [Authorize(Policy = AuthorizationPolicies.CanCreate)]
    [HttpPost("{evenementId:int}/participants")]
    public async Task<ActionResult<EvenementParticipantDto>> AddParticipant(int evenementId, [FromBody] CreateUpdateEvenementParticipantDto payload)
    {
        var evt = await context.Evenements.FindAsync(evenementId);
        if (evt is null)
            return NotFound("Événement non trouvé");

        var participant = new EvenementParticipant
        {
            EvenementId = evenementId,
            MembreId = payload.MembreId,
            PersonneId = payload.PersonneId,
            StatutParticipation = payload.StatutParticipation ?? "Confirmé",
            EstPresent = false,
            Remarques = payload.Remarques,
            NombreAccompagnants = payload.NombreAccompagnants ?? 0,
            DateCreation = DateTime.UtcNow
        };

        context.EvenementParticipants.Add(participant);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetParticipant), new { evenementId, participantId = participant.EvenementParticipantId }, MapParticipantToDto(participant));
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{evenementId:int}/participants")]
    public async Task<ActionResult<IEnumerable<EvenementParticipantDto>>> GetParticipants(int evenementId)
    {
        var evt = await context.Evenements.FindAsync(evenementId);
        if (evt is null)
            return NotFound("Événement non trouvé");

        var participants = await context.EvenementParticipants
            .Where(p => p.EvenementId == evenementId)
            .OrderByDescending(p => p.DateCreation)
            .ToListAsync();

        return Ok(participants.Select(MapParticipantToDto));
    }

    [Authorize(Policy = AuthorizationPolicies.CanRead)]
    [HttpGet("{evenementId:int}/participants/{participantId:int}")]
    public async Task<ActionResult<EvenementParticipantDto>> GetParticipant(int evenementId, int participantId)
    {
        var participant = await context.EvenementParticipants
            .FirstOrDefaultAsync(p => p.EvenementParticipantId == participantId && p.EvenementId == evenementId);

        if (participant is null)
            return NotFound("Participant non trouvé");

        return Ok(MapParticipantToDto(participant));
    }

    [Authorize(Policy = AuthorizationPolicies.CanUpdate)]
    [HttpPut("{evenementId:int}/participants/{participantId:int}")]
    public async Task<IActionResult> UpdateParticipant(int evenementId, int participantId, [FromBody] CreateUpdateEvenementParticipantDto payload)
    {
        var participant = await context.EvenementParticipants
            .FirstOrDefaultAsync(p => p.EvenementParticipantId == participantId && p.EvenementId == evenementId);

        if (participant is null)
            return NotFound("Participant non trouvé");

        participant.MembreId = payload.MembreId ?? participant.MembreId;
        participant.PersonneId = payload.PersonneId ?? participant.PersonneId;
        participant.StatutParticipation = payload.StatutParticipation ?? participant.StatutParticipation;
        participant.Remarques = payload.Remarques ?? participant.Remarques;
        participant.NombreAccompagnants = payload.NombreAccompagnants ?? participant.NombreAccompagnants;
        participant.DateModification = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.CanDelete)]
    [HttpDelete("{evenementId:int}/participants/{participantId:int}")]
    public async Task<IActionResult> RemoveParticipant(int evenementId, int participantId)
    {
        var participant = await context.EvenementParticipants
            .FirstOrDefaultAsync(p => p.EvenementParticipantId == participantId && p.EvenementId == evenementId);

        if (participant is null)
            return NotFound("Participant non trouvé");

        context.EvenementParticipants.Remove(participant);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // Helpers
    private static EvenementDto MapToDto(Evenement evt)
    {
        return new EvenementDto
        {
            EvenementId = evt.EvenementId,
            Code = evt.Code,
            Titre = evt.Titre,
            Description = evt.Description,
            DateEvenement = evt.DateEvenement,
            HeureDebut = evt.HeureDebut,
            HeureFin = evt.HeureFin,
            Lieu = evt.Lieu,
            AdresseComplete = evt.AdresseComplete,
            Ville = evt.Ville,
            CodePostal = evt.CodePostal,
            LocalisationMap = evt.LocalisationMap,
            TypeEvenementId = evt.TypeEvenementId,
            TypeEvenementLibelle = evt.TypeEvenementNav?.Libelle,
            OrganisationId = evt.OrganisationId,
            StatutEvenement = evt.StatutEvenement,
            CapaciteMaximum = evt.CapaciteMaximum,
            EstPublic = evt.EstPublic,
            EstVirtuel = evt.EstVirtuel,
            LienVirtuel = evt.LienVirtuel,
            NombreParticipantsConfirmes = evt.Participants?.Count(p => p.StatutParticipation == "Confirmé") ?? 0,
            NombreParticipantsPresents = evt.Participants?.Count(p => p.EstPresent) ?? 0,
            DateCreation = evt.DateCreation,
            DateModification = evt.DateModification
        };
    }

    private static EvenementParticipantDto MapParticipantToDto(EvenementParticipant participant)
    {
        return new EvenementParticipantDto
        {
            EvenementParticipantId = participant.EvenementParticipantId,
            EvenementId = participant.EvenementId,
            MembreId = participant.MembreId,
            PersonneId = participant.PersonneId,
            StatutParticipation = participant.StatutParticipation,
            EstPresent = participant.EstPresent,
            DateArrivee = participant.DateArrivee,
            DateDepart = participant.DateDepart,
            Remarques = participant.Remarques,
            NombreAccompagnants = participant.NombreAccompagnants,
            DateCreation = participant.DateCreation,
            DateModification = participant.DateModification
        };
    }
}
