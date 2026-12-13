// <copyright file="WmsShipmentsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Outbound shipments assembled from staged load units.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/shipments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsShipmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists shipments.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of shipments.</returns>
    [HttpGet("", Name = "wms.shipments.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShipmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] ShipmentFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Creates a shipment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment data.</returns>
    [HttpPost("", Name = "wms.shipments.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateShipmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsShipmentPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var shipment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.shipment_created", "Shipment created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(shipment, message));
    }

    /// <summary>Reads a shipment.</summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment data.</returns>
    [HttpGet("{id:guid}", Name = "wms.shipments.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new GetShipmentQuery(id), "wms.messages.shipment_retrieved", "Shipment retrieved", cancellationToken);

    /// <summary>Prints the shipping label.</summary>
    /// <param name="id">The shipment.</param>
    /// <param name="format">"zpl" or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label file.</returns>
    [HttpGet("{id:guid}/label", Name = "wms.shipments.label")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Label(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(new GetShipmentLabelCommand(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = $"inline; filename=\"{label.FileName}\"";
        return File(label.Content.ToArray(), label.ContentType);
    }

    /// <summary>Dispatches a shipment.</summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment data.</returns>
    [HttpPost("{id:guid}/dispatch", Name = "wms.shipments.dispatch")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Dispatch(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new DispatchShipmentCommand(id), "wms.messages.shipment_dispatched", "Shipment dispatched", cancellationToken);

    /// <summary>Cancels a shipment that is neither on a manifest nor dispatched.</summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.shipments.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new CancelShipmentCommand(id), "wms.messages.shipment_cancelled", "Shipment cancelled", cancellationToken);

    private async Task<IActionResult> RespondAsync(IRequest<ShipmentDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var shipment = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(shipment, message));
    }

    private async Task<IActionResult> ListAsync(ShipmentFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListShipmentsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.Status, filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.shipments_retrieved", "Shipments", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
