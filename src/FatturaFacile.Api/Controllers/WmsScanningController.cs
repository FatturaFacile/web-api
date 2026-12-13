// <copyright file="WmsScanningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Scanning;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Wms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Barcode and RFID scanning: decoding, lookup, guided flows and the supervisor console.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/scanning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsScanningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Decodes a scan without any lookup.</summary>
    /// <param name="command">The scan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decoded scan.</returns>
    [HttpPost("decode", Name = "wms.scanning.decode")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DecodedScan>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Decode([FromBody] DecodeScanCommand command, CancellationToken cancellationToken) =>
        RespondAsync(command, "wms.messages.scan_decoded", "Scan decoded", cancellationToken);

    /// <summary>Decodes a scan and resolves it to its records.</summary>
    /// <param name="command">The scan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decoded scan, its records and the feedback.</returns>
    [HttpPost("resolve", Name = "wms.scanning.resolve")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResolvedScanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resolve([FromBody] ResolveScanCommand command, CancellationToken cancellationToken) =>
        RespondAsync(command, "wms.messages.scan_resolved", "Scan resolved", cancellationToken);

    /// <summary>Reads the reference data of the scanning app.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference data.</returns>
    [HttpGet("reference", Name = "wms.scanning.reference")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScanReferenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Reference(CancellationToken cancellationToken) =>
        RespondAsync(new GetScanReferenceQuery(), "wms.messages.scan_reference_retrieved", "Scanning reference", cancellationToken);

    /// <summary>Lists logged scans.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of scans.</returns>
    [HttpGet("events", Name = "wms.scanning.events")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScanEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Events([FromQuery] ScanEventFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Reads the figures of the last 24 hours.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("overview", Name = "wms.scanning.overview")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScanOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Overview([FromQuery(Name = "warehouse_id")] string? warehouseId, CancellationToken cancellationToken) =>
        RespondAsync(new GetScanOverviewQuery(warehouseId), "wms.messages.scan_overview_retrieved", "Scanning overview", cancellationToken);

    /// <summary>Checks one scan of a guided flow.</summary>
    /// <param name="workflow">The flow.</param>
    /// <param name="body">The scan and its context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The feedback.</returns>
    [HttpPost("workflows/{workflow}/verify", Name = "wms.scanning.workflows.verify")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VerifiedScanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Verify(string workflow, [FromBody] ScanWorkflowBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return VerifyCoreAsync(workflow, body, cancellationToken);
    }

    /// <summary>Posts one step of a guided flow.</summary>
    /// <param name="workflow">The flow.</param>
    /// <param name="body">The scan, its context and the client event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; a refused step answers 422 with it.</returns>
    [HttpPost("workflows/{workflow}/commit", Name = "wms.scanning.workflows.commit")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanSubmitResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Commit(string workflow, [FromBody] ScanWorkflowBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CommitCoreAsync(workflow, body, cancellationToken);
    }

    private async Task<IActionResult> VerifyCoreAsync(string workflow, ScanWorkflowBody body, CancellationToken cancellationToken)
    {
        return WmsScanWorkflows.Guided.Contains(workflow, StringComparer.Ordinal)
            ? await RespondAsync(new VerifyScanCommand(workflow, body.ToData()), "wms.messages.scan_verified", "Scan verified", cancellationToken).ConfigureAwait(false)
            : NotFound();
    }

    private async Task<IActionResult> CommitCoreAsync(string workflow, ScanWorkflowBody body, CancellationToken cancellationToken)
    {
        if (!WmsScanWorkflows.Guided.Contains(workflow, StringComparer.Ordinal))
        {
            return NotFound();
        }

        var data = body.ToData();
        var input = new ScanEventInput
        {
            ClientEventUuid = body.ClientEventUuid,
            DeviceUid = data.DeviceUid,
            SequenceNumber = body.SequenceNumber,
            ScannedAt = body.ScannedAt,
            Workflow = workflow,
            Payload = data,
        };
        var result = await mediator.Send(new CommitScanCommand(input), cancellationToken).ConfigureAwait(false);
        if (result is { Conflict: { } conflict, AlreadyProcessed: false })
        {
            return UnprocessableEntity(new ApiResponse<ScanSubmitResultDto>(Success: false, conflict.Message, result));
        }

        var message = await messages.TranslateAsync("wms.messages.scan_committed", "Scan processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RespondAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    private async Task<IActionResult> ListAsync(ScanEventFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListScanEventsQuery(GridRequestReader.Read(Request.Query))
        {
            DeviceId = filters.DeviceId,
            WarehouseId = filters.WarehouseId,
            UserId = filters.UserId,
            Workflow = filters.Workflow,
            Signal = filters.Signal,
            Search = filters.Search,
            From = filters.From?.ToUniversalTime(),
            To = filters.To?.ToUniversalTime(),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.scan_events_retrieved", "Scan events", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
