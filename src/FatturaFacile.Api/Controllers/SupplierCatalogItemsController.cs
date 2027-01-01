// <copyright file="SupplierCatalogItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The vocabularies and the articles of the supplier price lists, module "supplier_catalog".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierCatalogHttp.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCatalogItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The vocabularies.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("catalogs", Name = "supplier-catalog.catalogs")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Catalogs(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCatalogLookupsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Searches the articles.</summary>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("items", Name = "supplier-catalog.items.index")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListCatalogItemsQuery(SupplierCatalogHttp.ReadFilter(Request.Query), page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Counts the facets of a search.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("items/facets", Name = "supplier-catalog.items.facets")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Facets(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCatalogItemFacetsQuery(SupplierCatalogHttp.ReadFilter(Request.Query)), cancellationToken).ConfigureAwait(false)));

    /// <summary>One article with the competing offers.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("items/{id:guid}", Name = "supplier-catalog.items.show")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetCatalogItemQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates or links the product of an article.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("items/{id:guid}/promote", Name = "supplier-catalog.items.promote")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Promote(Guid id, [FromBody] PromoteCatalogItemInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PromoteCatalogItemCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = result.Created
            ? await messages.TranslateAsync("supplier_catalog.messages.item_promoted", "Product created from the article", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("supplier_catalog.messages.item_linked", "Article linked to an existing product", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
