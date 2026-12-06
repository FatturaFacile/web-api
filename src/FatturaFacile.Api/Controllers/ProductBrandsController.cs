// <copyright file="ProductBrandsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Product brands of the active tenant (Laravel "ProductBrandController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/brands")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProductBrandsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the brands.
    /// </summary>
    public const string Module = "invoicing";

    private const string Resource = "product_brand";

    /// <summary>
    /// Lists the brands by name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The brands.</returns>
    [HttpGet(Name = "catalog.brands.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductBrandDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var brands = await mediator.Send(new ListCatalogItemsQuery<ProductBrand, ProductBrandDto>(b => b.Name), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(brands, message));
    }

    /// <summary>
    /// Gets a brand.
    /// </summary>
    /// <param name="id">The brand identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The brand.</returns>
    [HttpGet("{id:guid}", Name = "catalog.brands.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductBrandDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var brand = await mediator.Send(new GetCatalogItemQuery<ProductBrand, ProductBrandDto>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(brand, message));
    }

    /// <summary>
    /// Creates a brand. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The brand fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created brand.</returns>
    [HttpPost(Name = "catalog.brands.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductBrandDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveProductBrandCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ProductBrandPayload.Parse(body);
        var brand = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.brands.show", new { id = brand.Id, version = "1" }, ApiResponse.Success(brand, message));
    }

    /// <summary>
    /// Updates the supplied fields of a brand.
    /// </summary>
    /// <param name="id">The brand identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated brand.</returns>
    [HttpPut("{id:guid}", Name = "catalog.brands.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductBrandDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveProductBrandCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ProductBrandPayload.Parse(body);
        var brand = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(brand, message));
    }

    /// <summary>
    /// Deletes a brand.
    /// </summary>
    /// <param name="id">The brand identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.brands.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCatalogItemCommand<ProductBrand>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
