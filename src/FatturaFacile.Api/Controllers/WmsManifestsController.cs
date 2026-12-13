// <copyright file="WmsManifestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Manifests;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// End-of-day carrier manifests (bordero).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/manifests")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsManifestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists manifests.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of manifests.</returns>
    [HttpGet("", Name = "wms.manifests.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ManifestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] ManifestFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Closes the manifest of a carrier.</summary>
    /// <param name="body">warehouse_id, shipping_carrier_id and optionally manifest_date.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manifest.</returns>
    [HttpPost("close", Name = "wms.manifests.close")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManifestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close([FromBody] JsonElement body, [FromServices] IValidator<CloseManifestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsShipmentPayload.CloseManifestAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var manifest = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.manifest_closed", "Manifest closed successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(manifest, message));
    }

    /// <summary>Reads a manifest.</summary>
    /// <param name="id">The manifest.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manifest with its shipments.</returns>
    [HttpGet("{id:guid}", Name = "wms.manifests.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ManifestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var manifest = await mediator.Send(new GetManifestQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.manifest_retrieved", "Manifest retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(manifest, message));
    }

    /// <summary>Prints a manifest.</summary>
    /// <param name="id">The manifest.</param>
    /// <param name="format">"html" for the HTML text; PDF otherwise.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    [HttpGet("{id:guid}/document", Name = "wms.manifests.document")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Document(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetManifestDocumentQuery(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        if (document.Html is { } html)
        {
            return Ok(ApiResponse.Success(new Dictionary<string, string>(StringComparer.Ordinal) { ["html"] = html }));
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{document.FileName}\"";
        return File(document.Pdf.ToArray(), "application/pdf");
    }

    /// <summary>Dispatches the shipments of a manifest.</summary>
    /// <param name="id">The manifest.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispatched manifest.</returns>
    [HttpPost("{id:guid}/dispatch", Name = "wms.manifests.dispatch")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManifestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispatch(Guid id, CancellationToken cancellationToken)
    {
        var manifest = await mediator.Send(new DispatchManifestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.manifest_dispatched", "Manifest dispatched", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(manifest, message));
    }

    private async Task<IActionResult> ListAsync(ManifestFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListManifestsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.ShippingCarrierId, filters.Status);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.manifests_retrieved", "Manifests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
