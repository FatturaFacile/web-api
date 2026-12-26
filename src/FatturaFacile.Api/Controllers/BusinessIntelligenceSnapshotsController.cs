// <copyright file="BusinessIntelligenceSnapshotsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Snapshots of saved queries and dashboards.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BusinessIntelligenceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BusinessIntelligenceSnapshotsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The snapshots of a saved query or of a dashboard, without their figures.</summary>
    /// <param name="sourceType">dashboard or saved_query.</param>
    /// <param name="sourceId">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("snapshots", Name = "business-intelligence.snapshots.index")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SnapshotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "source_type")] string? sourceType, [FromQuery(Name = "source_id")] Guid? sourceId, CancellationToken cancellationToken)
    {
        var query = new ListSnapshotsQuery(GridRequestReader.Read(Request.Query), sourceType, sourceId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("snapshotsListed", "Snapshots retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Takes a snapshot now. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("snapshots", Name = "business-intelligence.snapshots.store")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SnapshotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SnapshotPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("snapshotTaken", "Snapshot taken", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A snapshot with its figures.</summary>
    /// <param name="id">The snapshot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("snapshots/{id:guid}", Name = "business-intelligence.snapshots.show")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<SnapshotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSnapshotQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("snapshotLoaded", "Snapshot retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>A snapshot of a saved query compared with the figures of today.</summary>
    /// <param name="id">The snapshot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("snapshots/{id:guid}/compare", Name = "business-intelligence.snapshots.compare")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module)]
    [ProducesResponseType<ApiResponse<SnapshotComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompareSnapshotQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("snapshotCompared", "Snapshot compared", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a snapshot (who took it, who may change its source, or an administrator).</summary>
    /// <param name="id">The snapshot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("snapshots/{id:guid}", Name = "business-intelligence.snapshots.destroy")]
    [ModuleAccess(BusinessIntelligenceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSnapshotCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(BusinessIntelligenceRoutes.Messages + key, fallback, cancellationToken);
}
