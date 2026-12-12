// <copyright file="WmsPickingCartsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.PickingCarts;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The picking carts and their compartments, module "wms" (Laravel "PickingCartController"): list, create, show, change and delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/carts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingCartsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the picking carts by code.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="status">The status to keep ("available", "in_use" or "maintenance").</param>
    /// <param name="search">Part of the code or the barcode.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of carts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.picking.carts.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PickingCartDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPickingCartsQuery(GridRequestReader.Read(Request.Query), warehouseId, status, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.picking_carts_retrieved", "Picking carts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a picking cart and one scannable compartment per slot.</summary>
    /// <param name="body">The cart.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cart created.</returns>
    [HttpPost("", Name = "wms.picking.carts.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingCartDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePickingCartCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreatePickingCartAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var cart = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_cart_created", "Picking cart created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(cart, message));
    }

    /// <summary>Reads a picking cart.</summary>
    /// <param name="id">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cart with its compartments.</returns>
    [HttpGet("{id:guid}", Name = "wms.picking.carts.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingCartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var cart = await mediator.Send(new GetPickingCartQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_cart_retrieved", "Picking cart retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cart, message));
    }

    /// <summary>Changes a picking cart: only the fields that are sent change.</summary>
    /// <param name="id">The cart.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cart with its compartments.</returns>
    [HttpPut("{id:guid}", Name = "wms.picking.carts.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingCartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePickingCartCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdatePickingCartAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var cart = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_cart_updated", "Picking cart updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cart, message));
    }

    /// <summary>Removes a picking cart and its compartments; a cart in use cannot be removed.</summary>
    /// <param name="id">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.picking.carts.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePickingCartCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
