// <copyright file="ShiftPlanningPeriodsController.cs" company="Fattura Facile">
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

/// <summary>The roster periods of the planner: generating, the scheduler matrix, publishing and locking.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/shift-planning/periods")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ShiftPlanningPeriodsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "shift_planning";

    /// <summary>Lists the roster periods that overlap a window of dates, latest first. Query: "period_type", "from" and "to".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "shift-planning.periods.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RosterPeriodDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new ListRosterPeriodsQuery(query.PeriodType, query.From, query.To), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.periods", "Roster periods", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a draft weekly or monthly roster from a rotation pattern (5x2, 6x6) or as a copy of a previous period. The generated shifts
    /// carry their compliance findings. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("generate", Name = "shift-planning.periods.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterGenerationResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateRosterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShiftPlanningPayload.GenerateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("shift_planning.message.period_generated", "Roster generated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Freezes a published roster as the baseline handed to payroll.</summary>
    /// <param name="id">The roster period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/lock", Name = "shift-planning.periods.lock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lock(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LockRosterPeriodCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.period_locked", "Roster locked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The scheduler grid grouped by employee (scheduled against contractual hours) or by role, the open shifts, the coverage heatmap and
    /// the labour cost totals. Query: "group_by" (employee or role).
    /// </summary>
    /// <param name="id">The roster period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/matrix", Name = "shift-planning.periods.matrix")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RosterMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Matrix(Guid id, CancellationToken cancellationToken)
    {
        var query = ShiftPlanningQuery.Read(Request.Query);
        var result = await mediator.Send(new GetRosterMatrixQuery(id, query.GroupBy), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.matrix", "Roster matrix", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Re-checks every assigned shift and publishes the draft roster; a blocking finding answers 422 and nothing changes.</summary>
    /// <param name="id">The roster period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/publish", Name = "shift-planning.periods.publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RosterPublishResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PublishRosterCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "shift_planning.message.period_published", "Roster published", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
