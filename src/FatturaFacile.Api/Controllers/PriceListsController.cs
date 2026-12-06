// <copyright file="PriceListsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Price lists of the active tenant (Laravel "PriceListController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/price-lists")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PriceListsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the price lists.
    /// </summary>
    public const string Module = "invoicing";

    private const string Resource = "price_list";

    /// <summary>
    /// Lists the price lists by priority then name, without their items.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price lists.</returns>
    [HttpGet(Name = "catalog.price-lists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PriceListDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var lists = await mediator.Send(new ListPriceListsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lists, message));
    }

    /// <summary>
    /// Resolves the unit price of a product ("product_id" required; "contact_id", "quantity" and "date" optional).
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved price.</returns>
    [HttpGet("resolve-price", Name = "catalog.price-lists.resolve-price")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ResolvedPriceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ResolvePrice([FromServices] IValidator<ResolvePriceQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new ResolvePriceQuery
        {
            ProductId = reader.ReadGuid(fields, "product_id"),
            ContactId = reader.ReadGuid(fields, "contact_id"),
            Quantity = reader.ReadDecimal(fields, "quantity"),
            Date = reader.ReadDate(fields, "date"),
        };
        var price = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.messages.price_resolved", "Price resolved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(price, message));
    }

    /// <summary>
    /// Gets a price list with its items.
    /// </summary>
    /// <param name="id">The price list identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price list.</returns>
    [HttpGet("{id:guid}", Name = "catalog.price-lists.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PriceListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new GetPriceListQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Creates a price list. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The price list fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created price list.</returns>
    [HttpPost(Name = "catalog.price-lists.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceListDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePriceListCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PriceListPayload.Parse(body);
        var list = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.price-lists.show", new { id = list.Id, version = "1" }, ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Updates the supplied fields of a price list; supplied items replace the stored ones.
    /// </summary>
    /// <param name="id">The price list identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated price list.</returns>
    [HttpPut("{id:guid}", Name = "catalog.price-lists.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePriceListCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PriceListPayload.Parse(body);
        var list = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Deletes a price list and its items.
    /// </summary>
    /// <param name="id">The price list identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.price-lists.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePriceListCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
