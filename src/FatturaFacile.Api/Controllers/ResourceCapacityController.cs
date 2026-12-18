// <copyright file="ResourceCapacityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResourceCapacity;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The capacity of the workforce, module "resource_planning": heatmap, snapshots, candidate suggestions and billable utilization.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/resource-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResourceCapacityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "resource_planning";
    private const int RowsPerPage = 200;

    /// <summary>The capacity heatmap: one row per employee, one cell per week or day.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("capacity/heatmap", Name = "resource-planning.capacity.heatmap")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Heatmap(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRpHeatmapQuery(RpWindowReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.heatmap", "Capacity heatmap retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the weekly capacity snapshots.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("capacity/snapshots", Name = "resource-planning.capacity.snapshots")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Snapshots(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpSnapshotsQuery(GridRequestReader.Read(Request.Query, RowsPerPage), RpWindowReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.TranslateAsync("rp.message.snapshots", "Capacity snapshots retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, page.ToMeta()));
    }

    /// <summary>Recomputes the weekly capacity snapshots of a window. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("capacity/snapshots/recalculate", Name = "resource-planning.capacity.recalculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recalculate([FromBody] JsonElement body, [FromServices] IValidator<RecalculateRpSnapshotsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.RecalculateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.snapshots_recalculated", "Snapshots recalculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Ranks the employees that fit a role.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("candidates/search", Name = "resource-planning.candidates.search")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Candidates([FromBody] JsonElement body, [FromServices] IValidator<SearchRpCandidatesQuery> validator, CancellationToken cancellationToken)
    {
        var query = await RpPayload.CandidatesAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.candidates", "Candidates retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Billable utilization, target against actual.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/billable-utilization", Name = "resource-planning.reports.utilization")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Utilization(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRpUtilizationQuery(RpWindowReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.utilization", "Billable utilization retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
