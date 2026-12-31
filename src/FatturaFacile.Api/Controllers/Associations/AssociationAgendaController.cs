// <copyright file="AssociationAgendaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The agenda of meetings and the decisions of the board.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationAgendaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Removes a point of the agenda before the meeting is held.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("agenda-items/{id:guid}", Name = "associations.agenda-items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveAgendaItemCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Records the decision of the board on an enrolment application put on the agenda.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The point with its decision.</returns>
    [HttpPost("agenda-items/{id:guid}/decision", Name = "associations.agenda-items.decision")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgendaItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Decide(Guid id, [FromBody] DecideAgendaItemPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return DecideCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> DecideCoreAsync(Guid id, DecideAgendaItemPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DecideAgendaItemCommand(id, payload.Approved, payload.Notes), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.agenda_decision_recorded", "Decision recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
