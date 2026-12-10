// <copyright file="SpecialPricesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.SpecialPrices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The prices agreed with one customer for one product, module "pricing" (Laravel "SpecialPriceController"). Every change
/// lands in the price history.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/special-prices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SpecialPricesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "special_price";

    /// <summary>Lists the special prices as a grid page, newest first; the customer, the product and the currency narrow the list.</summary>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="productId">The product to keep.</param>
    /// <param name="currency">The currency to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of special prices, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.special-prices.index")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerSpecialPriceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "customer_id")] Guid? customerId,
        [FromQuery(Name = "product_id")] Guid? productId,
        [FromQuery(Name = "currency")] string? currency,
        CancellationToken cancellationToken)
    {
        var query = new ListSpecialPricesQuery(GridRequestReader.Read(Request.Query), customerId, productId, currency);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a special price; it needs a fixed price or a discount cascade. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created special price.</returns>
    [HttpPost("", Name = "pricing.special-prices.store")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerSpecialPriceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSpecialPriceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.SpecialPriceAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var price = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("pricing.special-prices.show", new { id = price.Id, version = "1" }, ApiResponse.Success(price, message));
    }

    /// <summary>Gets a special price.</summary>
    /// <param name="id">The special price identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The special price.</returns>
    [HttpGet("{id:guid}", Name = "pricing.special-prices.show")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<CustomerSpecialPriceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var price = await mediator.Send(new GetSpecialPriceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(price, message));
    }

    /// <summary>Updates the supplied fields of a special price.</summary>
    /// <param name="id">The special price identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated special price.</returns>
    [HttpPut("{id:guid}", Name = "pricing.special-prices.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerSpecialPriceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveSpecialPriceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.SpecialPriceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var price = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(price, message));
    }

    /// <summary>Deletes a special price; the deletion is written in the price history.</summary>
    /// <param name="id">The special price identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "pricing.special-prices.destroy")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSpecialPriceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
