// <copyright file="InventoryShipmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Shipments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shipments booked with the carriers of the active tenant (Laravel "ShippingController" and "CarrierIntegrationController", module
/// "inventory"): booking, tracking, label and cancellation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/shipments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryShipmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Books a shipment with the driver of a carrier and stores its tracking number and label. A local carrier makes its own. The carrier
    /// must be active; a carrier that refuses the booking or cannot be reached answers 502. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The fields of the shipment.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment with its tracking history.</returns>
    [HttpPost("", Name = "inventory.shipments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<BookShipmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ShipmentPayload.Book(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var shipment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shipments.booked", "Shipment booked successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(shipment, message));
    }

    /// <summary>
    /// Gets a shipment with its tracking history.
    /// </summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment with its tracking history.</returns>
    [HttpGet("{id:guid}", Name = "inventory.shipments.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var shipment = await mediator.Send(new GetShipmentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shipments.retrieved", "Shipment retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(shipment, message));
    }

    /// <summary>
    /// Downloads the label of a shipment in the format of its carrier: an HTML page for a local carrier, a PDF or PNG file, or ZPL text.
    /// </summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label.</returns>
    [HttpGet("{id:guid}/label", Name = "inventory.shipments.label")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Label(Guid id, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(new GetShipmentLabelQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return label.FileName is null ? File(label.Content.ToArray(), label.ContentType) : File(label.Content.ToArray(), label.ContentType, label.FileName);
    }

    /// <summary>
    /// Records a status of a shipment by hand, for the carriers that have no API. A delivered or cancelled shipment keeps its status.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The shipment.</param>
    /// <param name="body">The status.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment with its tracking history.</returns>
    [HttpPost("{id:guid}/tracking", Name = "inventory.shipments.tracking")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tracking(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddShipmentTrackingEventCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ShipmentPayload.Tracking(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var shipment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shipments.tracking_added", "Tracking event recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(shipment, message));
    }

    /// <summary>
    /// Asks the carrier of a shipment for news and stores what is new. A local carrier has none to give; a carrier that cannot be reached
    /// answers 502. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shipment with its tracking history.</returns>
    [HttpPost("{id:guid}/refresh", Name = "inventory.shipments.refresh")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var shipment = await mediator.Send(new RefreshShipmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shipments.refreshed", "Shipment tracking refreshed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(shipment, message));
    }

    /// <summary>
    /// Voids a shipment with the carrier when its API allows it; otherwise a shipment still booked is voided in the application only
    /// ("carrier_notified" is false). Delivered, returned and cancelled shipments are refused. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the carrier was told, and the shipment.</returns>
    [HttpPost("{id:guid}/cancel", Name = "inventory.shipments.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CancelShipmentResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelShipmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.shipments.cancelled", "Shipment cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
