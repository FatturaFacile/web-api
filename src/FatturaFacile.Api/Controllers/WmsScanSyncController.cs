// <copyright file="WmsScanSyncController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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
}
