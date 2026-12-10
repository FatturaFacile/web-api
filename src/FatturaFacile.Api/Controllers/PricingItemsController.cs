// <copyright file="PricingItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The items (tiers and discount cascades) of a price list with a bulk save, module "pricing" (Laravel
/// "PriceListItemController"). Every change lands in the price history.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/price-lists/{listId:guid}/items")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PricingItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the advanced pricing endpoints.
    /// </summary>
    public const string Module = "pricing";

    private const string Resource = "price_list_item";
    private const int DefaultPerPage = 50;

    /// <summary>Lists the items of a price list as a grid page, by product then minimum quantity.</summary>
    /// <param name="listId">The price list.</param>
    /// <param name="productId">The product to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.items.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PriceListItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid listId, [FromQuery(Name = "product_id")] Guid? productId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPriceListItemsQuery(listId, GridRequestReader.Read(Request.Query, DefaultPerPage), productId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Adds an item to the price list. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="listId">The price list.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new item.</returns>
    [HttpPost("", Name = "pricing.items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceListItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid listId, [FromBody] JsonElement body, [FromServices] IValidator<SavePriceListItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.ItemAsync(listId, id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Creates or updates up to 1000 items by product, minimum quantity and validity start, in one transaction. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="listId">The price list.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of items created and updated.</returns>
    [HttpPost("bulk", Name = "pricing.items.bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkPriceListItemsResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Bulk(Guid listId, [FromBody] JsonElement body, [FromServices] IValidator<BulkSavePriceListItemsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.BulkAsync(listId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates the supplied fields of an item.</summary>
    /// <param name="listId">The price list.</param>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPut("{id:guid}", Name = "pricing.items.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid listId, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePriceListItemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.ItemAsync(listId, id, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>Deletes an item; the deletion is written in the price history.</summary>
    /// <param name="listId">The price list.</param>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "pricing.items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid listId, Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePriceListItemCommand(listId, id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
