// <copyright file="WmsScanSyncController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Offline work of the terminals: snapshot and queued events.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/sync")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsScanSyncController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the offline snapshot.</summary>
    /// <param name="query">since, warehouse_id, limit, offset and device_uid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    [HttpPost("pull", Name = "wms.sync.pull")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanSnapshotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pull([FromBody] PullScanSnapshotQuery query, CancellationToken cancellationToken)
    {
        var snapshot = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.sync_pulled", "Snapshot retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(snapshot, message));
    }

    /// <summary>Applies the offline queue of a terminal.</summary>
    /// <param name="command">The events.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One result per event.</returns>
    [HttpPost("push", Name = "wms.sync.push")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanPushSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Push([FromBody] PushScanEventsCommand command, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.sync_pushed", "Events processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>Lists the offline events, newest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of events.</returns>
    [HttpGet("logs", Name = "wms.sync.logs")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScanSyncLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Logs([FromQuery] ScanSyncLogFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, conflictsOnly: false, cancellationToken);
    }

    /// <summary>Lists the open conflicts, oldest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of conflicts.</returns>
    [HttpGet("conflicts", Name = "wms.sync.conflicts")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScanSyncLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Conflicts([FromQuery] ScanSyncLogFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, conflictsOnly: true, cancellationToken);
    }

    /// <summary>Records the decision on a conflicting offline event.</summary>
    /// <param name="id">The event.</param>
    /// <param name="body">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event after the decision.</returns>
    [HttpPost("conflicts/{id:guid}/resolve", Name = "wms.sync.conflicts.resolve")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanSyncLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resolve(Guid id, [FromBody] ScanConflictBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ResolveCoreAsync(id, body, cancellationToken);
    }

    private async Task<IActionResult> ResolveCoreAsync(Guid id, ScanConflictBody body, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new ResolveScanConflictCommand(id, body.Action, body.Note), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.sync_conflict_resolved", "Conflict processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }

    private async Task<IActionResult> ListAsync(ScanSyncLogFilterQuery filters, bool conflictsOnly, CancellationToken cancellationToken)
    {
        var query = new ListScanSyncLogsQuery(GridRequestReader.Read(Request.Query), conflictsOnly)
        {
            DeviceId = filters.DeviceId,
            UserId = filters.UserId,
            Workflow = filters.Workflow,
            SyncStatus = filters.SyncStatus,
            From = filters.From?.ToUniversalTime(),
            To = filters.To?.ToUniversalTime(),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.sync_logs_retrieved", "Offline events", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
