// <copyright file="FiscalOmnichannelController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.FiscalRetail;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>What the till and the web shops share: catalogue, stock holds, channel events and the retail hub.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/omnichannel")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalOmnichannelController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the catalogue with prices, promotions and sellable stock.</summary>
    /// <param name="posTerminalId">The till.</param>
    /// <param name="search">Part of name, SKU or barcode.</param>
    /// <param name="categoryId">The category.</param>
    /// <param name="priceListId">The price list.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="updatedSince">Only products changed from then on.</param>
    /// <param name="limit">The most products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("catalog", Name = "api.v1.fiscal-retail.omnichannel.catalog")]
    [ProducesResponseType<ApiResponse<RetailCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    public async Task<IActionResult> Catalog(
        [FromQuery(Name = "pos_terminal_id")] Guid? posTerminalId,
        [FromQuery] string? search,
        [FromQuery(Name = "category_id")] Guid? categoryId,
        [FromQuery(Name = "price_list_id")] Guid? priceListId,
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery(Name = "updated_since")] DateTimeOffset? updatedSince,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailCatalogQuery(posTerminalId, search, categoryId, priceListId, warehouseId, updatedSince, limit), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.catalog_retrieved", "Catalogue retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the stock across the channels.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="limit">The most products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("stock", Name = "api.v1.fiscal-retail.omnichannel.stock")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailStockLevelDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Stock([FromQuery(Name = "warehouse_id")] Guid? warehouseId, [FromQuery] int? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailStockQuery(warehouseId, limit), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.stock_retrieved", "Stock levels retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Holds stock for the lines of an order, all or nothing.</summary>
    /// <param name="body">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("reservations", Name = "api.v1.fiscal-retail.omnichannel.reservations.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailStockReservationDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reserve([FromBody] ReserveRetailStockCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.stock_held", "Stock held.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Ends the holds of an order that became a sale.</summary>
    /// <param name="reference">The order reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("reservations/{reference}/commit", Name = "api.v1.fiscal-retail.omnichannel.reservations.commit")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailReservationClosedDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Commit(string reference, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseRetailReservationCommand(reference, RetailStockReservationStatuses.Committed), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.reservations_committed", "Stock holds committed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gives back the holds of a dropped order.</summary>
    /// <param name="reference">The order reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("reservations/{reference}/release", Name = "api.v1.fiscal-retail.omnichannel.reservations.release")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailReservationClosedDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Release(string reference, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseRetailReservationCommand(reference, RetailStockReservationStatuses.Released), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.reservations_released", "Stock holds released.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the channel feed, oldest first.</summary>
    /// <param name="after">The last position seen.</param>
    /// <param name="type">The kind.</param>
    /// <param name="limit">The most events.</param>
    /// <param name="latest">Whether to return the newest events.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("events", Name = "api.v1.fiscal-retail.omnichannel.events")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailChannelEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Events(
        [FromQuery] int? after,
        [FromQuery] string? type,
        [FromQuery] int? limit,
        [FromQuery] string? latest,
        CancellationToken cancellationToken)
    {
        var newest = string.Equals(latest, "1", StringComparison.Ordinal) || string.Equals(latest, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListRetailChannelEventsQuery(after, type, limit, newest), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.events_retrieved", "Channel events retrieved.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["next_cursor"] = result.NextCursor };
        return Ok(ApiResponse.Success(result.Events, message, meta));
    }

    /// <summary>Gets the figures of the retail hub.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("overview", Name = "api.v1.fiscal-retail.omnichannel.overview")]
    [ProducesResponseType<ApiResponse<RetailOverviewDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailOverviewQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.overview_retrieved", "Retail overview retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
