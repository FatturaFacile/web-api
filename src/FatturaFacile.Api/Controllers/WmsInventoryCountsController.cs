// <copyright file="WmsInventoryCountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.InventoryCounts;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The warehouse side of the inventory counts, module "wms" (Laravel "InventoryCountScanController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/inventory-counts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsInventoryCountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Records a burst of scans on a count.</summary>
    /// <param name="id">The count.</param>
    /// <param name="body">The burst.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/scan-burst", Name = "wms.inventory-counts.scan-burst")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScanBurst(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ScanWmsCountBurstCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingTaskPayload.BurstAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.count_scan_burst_recorded", "Scans recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reconciles a count: the counted lines are adjusted against the book stock.</summary>
    /// <param name="id">The count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reconcile", Name = "wms.inventory-counts.reconcile")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WmsCountReconciledDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReconcileWmsCountCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.count_reconciled", "Count reconciled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Summarises a count, line by line.</summary>
    /// <param name="id">The count.</param>
    /// <param name="reveal">Whether a blind count shows the book quantity (managers only).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/summary", Name = "wms.inventory-counts.summary")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<WmsCountSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(Guid id, [FromQuery] string? reveal, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWmsCountSummaryQuery(id, reveal), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.count_summary_retrieved", "Count summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
