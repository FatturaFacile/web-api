// <copyright file="ShiftPlanningRosterController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ShiftPlanning;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The roster of the planner: shifts assigned to employees or left open, checked against the labour rules.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/shift-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ShiftPlanningRosterController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "shift_planning";

    /// <summary>
    /// Creates a shift from a template, assigned to an employee or open. Blocking rules answer 422 with the rule codes; warnings are
    /// saved and returned with the recalculated labour cost. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("assignments", Name = "shift-planning.assignments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterAssignmentResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignmentsStore([FromBody] JsonElement body, [FromServices] IValidator<SaveRosterAssignmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.AssignmentAsync(assignmentId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("shift_planning.message.shift_saved", "Shift saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Assigns an open shift or drags a shift to another employee or day, with the same real-time checks.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("assignments/{id:guid}", Name = "shift-planning.assignments.move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterAssignmentResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignmentsMove(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRosterAssignmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.AssignmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("shift_planning.message.shift_saved", "Shift saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
