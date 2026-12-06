// <copyright file="ProcurementCatalogsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier catalogue of the active tenant (Laravel "SupplierCatalogController", module "procurement"): the entries per
/// supplier with their prices by quantity break, and the price lookup.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/catalogs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementCatalogsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the catalogue entries with their prices (the "supplier_id" and "internal_sku" filters and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.catalogs.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadCatalogs(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalogs_retrieved", "Catalogue entries retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Adds an item to the catalogue of a supplier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The entry fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created entry.</returns>
    [HttpPost("", Name = "procurement.catalogs.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCatalogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierCatalogCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierCatalogPayload.Parse(body).EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false);
        var catalog = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalog_created", "Catalogue entry created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.catalogs.show", new { id = catalog.Id, version = "1" }, ApiResponse.Success(catalog, message));
    }

    /// <summary>
    /// Gets a catalogue entry with every price of its list.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested entry.</returns>
    [HttpGet("{id:guid}", Name = "procurement.catalogs.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var catalog = await mediator.Send(new GetSupplierCatalogQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalog_retrieved", "Catalogue entry retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(catalog, message));
    }

    /// <summary>
    /// Changes the fields that were sent of a catalogue entry; the supplier cannot change.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed entry.</returns>
    [HttpPut("{id:guid}", Name = "procurement.catalogs.update")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierCatalogCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierCatalogPayload.Parse(body).EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var catalog = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalog_updated", "Catalogue entry updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(catalog, message));
    }

    /// <summary>
    /// Looks up the price of an entry for a quantity on a day: the price of the highest quantity break not above the
    /// quantity among the prices valid on the day (default 1 and today); the data is null when none applies.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The applicable price, or an empty data.</returns>
    [HttpGet("{id:guid}/price", Name = "procurement.catalogs.price")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierPriceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Price(Guid id, CancellationToken cancellationToken)
    {
        var price = await mediator.Send(ProcurementHttp.ReadCatalogPrice(id, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalog_price_retrieved", "Supplier price retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(price, message));
    }

    /// <summary>
    /// Adds a price to the list of an entry: two prices of the same quantity break and currency cannot be valid on the same
    /// day. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="body">The price fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created price.</returns>
    [HttpPost("{id:guid}/prices", Name = "procurement.catalogs.prices.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierPriceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePrice(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddSupplierPriceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierPricePayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var price = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.catalog_price_created", "Supplier price created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(price, message));
    }
}
