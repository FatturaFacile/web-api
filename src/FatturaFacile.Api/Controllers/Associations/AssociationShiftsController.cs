// <copyright file="AssociationShiftsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Shifts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The volunteer shifts and their substitutions.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationShiftsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Planned shifts of the coming days missing volunteers or waiting for a substitute.</summary>
    /// <param name="days">How far ahead to look.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shifts.</returns>
    [HttpGet("shifts/attention", Name = "associations.shifts.attention")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShiftAttentionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Attention([FromQuery] int? days, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListShiftsNeedingAttentionQuery(days), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.shifts_attention_loaded", "Shifts retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The volunteer cannot come and a substitute is needed.</summary>
    /// <param name="id">The assignment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the assignment.</returns>
    [HttpPost("shift-assignments/{id:guid}/substitution-request", Name = "associations.shift-assignments.substitution-request")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftAssignmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RequestSubstitution(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RequestShiftSubstitutionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.shift_substitution_requested", "Substitution requested", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Another volunteer takes the place.</summary>
    /// <param name="id">The assignment.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new assignment.</returns>
    [HttpPost("shift-assignments/{id:guid}/substitute", Name = "associations.shift-assignments.substitute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftAssignmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Substitute(Guid id, [FromBody] SubstituteShiftVolunteerPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return SubstituteCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> SubstituteCoreAsync(Guid id, SubstituteShiftVolunteerPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubstituteShiftVolunteerCommand(id, payload.VolunteerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.shift_substituted", "Substitute assigned", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
