// <copyright file="ShiftPlanningSwapsController.cs" company="Fattura Facile">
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

/// <summary>The swap inbox of the manager: the second step of the swap approval.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/shift-planning/swaps")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ShiftPlanningSwapsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "shift_planning";

    /// <summary>
    /// Lists the swap requests of the company. Requests waiting for approval carry the compliance impact of both employees, before and
    /// after the exchange. Query: "status".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "shift-planning.swaps.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterSwapDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListRosterSwapsQuery(GridRequestReader.Read(Request.Query), query.Status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("shift_planning.message.swaps", "Swap requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// The second step of the swap approval. Approving re-validates both employees and exchanges the shifts; a blocking rule answers 422 and
    /// the request stays pending. Rejecting needs a reason.
    /// </summary>
    /// <param name="id">The swap request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/decision", Name = "shift-planning.swaps.decision")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterSwapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decision(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DecideSwapCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.DecisionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("shift_planning.message.swap_decided", "Swap decided", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
