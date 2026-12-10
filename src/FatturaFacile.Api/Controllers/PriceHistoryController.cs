// <copyright file="PriceHistoryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The read-only price history, newest change first, module "pricing" (Laravel "PriceHistoryController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/price-history")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PriceHistoryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "price_history";

    /// <summary>Lists the price changes as a grid page; the price list, the item and the product narrow the list.</summary>
    /// <param name="priceListId">The price list to keep.</param>
    /// <param name="priceListItemId">The price list item to keep.</param>
    /// <param name="productId">The product to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of changes, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.history.index")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PriceListHistoryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "price_list_id")] Guid? priceListId,
        [FromQuery(Name = "price_list_item_id")] Guid? priceListItemId,
        [FromQuery(Name = "product_id")] Guid? productId,
        CancellationToken cancellationToken)
    {
        var query = new ListPriceHistoryQuery(GridRequestReader.Read(Request.Query), priceListId, priceListItemId, productId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
