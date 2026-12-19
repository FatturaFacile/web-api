// <copyright file="ShiftPlanningSelfController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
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

/// <summary>The self-service of the employee: own published shifts, the open shifts marketplace, shift swaps and the team calendar.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/shift-planning/my")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ShiftPlanningSelfController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "shift_planning_self";

    /// <summary>Lists the open shifts of published rosters the employee could claim. Query: "from" and "to" (default: the next 30 days).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("open-shifts", Name = "shift-planning.my.open-shifts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterAssignmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OpenShifts(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListOpenShiftsQuery(query.From, query.To), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.open_shifts", "Open shifts", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Claims an open shift of a published roster. A blocking compliance finding answers 422 and the shift stays open.</summary>
    /// <param name="id">The open shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("open-shifts/{id:guid}/claim", Name = "shift-planning.my.claim")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterAssignmentResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Claim(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ClaimOpenShiftCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.shift_claimed", "Shift claimed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the published shifts of the employee with the tags of the supplements. Query: "from" and "to" (default: the next 30 days).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shifts", Name = "shift-planning.my.shifts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterAssignmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Shifts(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListMyShiftsQuery(query.From, query.To), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.my_shifts", "My shifts", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the colleagues that could take a shift without breaking a blocking rule, with their upcoming shifts for a one-to-one exchange.</summary>
    /// <param name="id">The shift of the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("shifts/{id:guid}/eligible-peers", Name = "shift-planning.my.eligible-peers")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterEligiblePeerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EligiblePeers(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEligibleSwapPeersQuery(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.eligible_peers", "Eligible colleagues", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the swaps the employee requested, those offered to the employee and the broadcasts waiting for a colleague. Query: "status".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("swaps", Name = "shift-planning.my.swaps")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterSwapDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Swaps(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListMySwapsQuery(GridRequestReader.Read(Request.Query), query.Status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("shift_planning.message.my_swaps", "My swap requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Offers an own shift to a colleague (optionally against one of the colleague's shifts) or, without a colleague, to every
    /// qualified colleague. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("swaps", Name = "shift-planning.my.swaps.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterSwapDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SwapsStore([FromBody] JsonElement body, [FromServices] IValidator<RequestShiftSwapCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.SwapAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("shift_planning.message.swap_requested", "Swap requested", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The first step of the swap approval: the colleague accepts ("approve") or declines ("reject"). Accepting is checked against the colleague's own plan.</summary>
    /// <param name="id">The swap request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("swaps/{id:guid}/respond", Name = "shift-planning.my.swaps.respond")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterSwapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SwapsRespond(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RespondToSwapCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.RespondAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.swap_answered", "Answer recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the published shifts of the colleagues who share a roster with the employee: name, template and time only. Query: "from" and "to" (default: the next 30 days).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("team-shifts", Name = "shift-planning.my.team-shifts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterTeamShiftDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TeamShifts(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListTeamShiftsQuery(query.From, query.To), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.team_shifts", "Team shifts", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
