// <copyright file="MrpPlanningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.MrpPlanning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Proposals;
using FatturaFacile.Application.MrpPlanning.Runs;
using FatturaFacile.Application.MrpPlanning.Schedule;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Material and capacity requirements planning, modules "mrp_planning" and "mrp_release".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mrp")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MrpPlanningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Planning = "mrp_planning";

    private const string Release = "mrp_release";

    /// <summary>Lists the runs.</summary>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs", Name = "mrp.runs.index")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MrpRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Runs([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMrpRunsQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("mrpApi.message.runs", "MRP runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Executes a run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs", Name = "mrp.runs.store")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrpRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute([FromBody] JsonElement body, [FromServices] IValidator<ExecuteMrpRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MrpPlanningPayload.RunAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var (key, fallback) = string.Equals(result.Status, MrpVocabulary.Failed, StringComparison.Ordinal)
            ? ("mrpApi.message.run_failed", "The run failed")
            : ("mrpApi.message.run_completed", "MRP run completed");
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a run with its indicators.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{id:guid}", Name = "mrp.runs.show")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MrpRunSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMrpRunQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.run", "MRP run", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Places the proposed production orders again with finite capacity.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The optional scheduling direction.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{id:guid}/auto-level", Name = "mrp.runs.auto-level")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrpAutoLevelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AutoLevel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<AutoLevelMrpRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MrpPlanningPayload.AutoLevelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.leveled", "Capacity leveled", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the Gantt of a run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="workCenterIds">The work centers.</param>
    /// <param name="plainIds">The work centers without brackets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{id:guid}/gantt", Name = "mrp.runs.gantt")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MrpGanttDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Gantt(Guid id, [FromQuery(Name = "from")] string? from, [FromQuery(Name = "to")] string? to, [FromQuery(Name = "work_center_ids[]")] string[]? workCenterIds, [FromQuery(Name = "work_center_ids")] string[]? plainIds, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMrpGanttQuery(id, from, to, [.. workCenterIds ?? [], .. plainIds ?? []]), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.gantt", "Capacity schedule", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the proposals of a run.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("proposals", Name = "mrp.proposals.index")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MrpProposalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Proposals([FromQuery] MrpProposalFilters filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(MrpProposalFilters.ToQuery(filters, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("mrpApi.message.proposals", "MRP proposals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the pegging tree of a proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("proposals/{id:guid}/pegging", Name = "mrp.proposals.pegging")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MrpPeggingTreeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pegging(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMrpPeggingQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.pegging", "Pegging tree", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves a schedule block.</summary>
    /// <param name="id">The block.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedule-blocks/{id:guid}/reschedule", Name = "mrp.schedule-blocks.reschedule")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrpRescheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RescheduleMrpBlockCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MrpPlanningPayload.RescheduleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.rescheduled", "Operation rescheduled", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Firms, releases or dismisses proposals.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("proposals/actions", Name = "mrp.proposals.actions")]
    [ModuleAccess(Release, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MrpActionResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Act([FromBody] JsonElement body, [FromServices] IValidator<ActOnMrpProposalsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MrpPlanningPayload.ActionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mrpApi.message.proposals_processed", "Proposals processed", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SuccessAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
