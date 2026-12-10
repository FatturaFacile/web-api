// <copyright file="InventoryProductVariantsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Product variants of the active tenant (Laravel "ProductVariantController", module "inventory"): the variants of a parent
/// product with their calculated stock, manual creation, generation from an attribute matrix, update and deletion.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/products")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryProductVariantsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the variants of a parent product with their calculated stock.
    /// </summary>
    /// <param name="parentId">The parent product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variants, ordered by SKU.</returns>
    [HttpGet("{parentId:guid}/variants", Name = "inventory.products.variants.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductVariantDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid parentId, CancellationToken cancellationToken)
    {
        var variants = await mediator.Send(new ListProductVariantsQuery(parentId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.listed", "Product variants retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(variants, message));
    }

    /// <summary>
    /// Creates one variant of a parent product. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="parentId">The parent product.</param>
    /// <param name="body">The variant fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created variant.</returns>
    [HttpPost("{parentId:guid}/variants", Name = "inventory.products.variants.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductVariantDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid parentId, [FromBody] JsonElement body, [FromServices] IValidator<CreateProductVariantCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ProductVariantPayload.Parse(body);
        var variant = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCreateCommand(parentId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.created", "Product variant created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.products.variants.show", new { variantId = variant.Id, version = "1" }, ApiResponse.Success(variant, message));
    }

    /// <summary>
    /// Generates the variants of a parent product from an attribute matrix; combinations that already exist are skipped. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="parentId">The parent product.</param>
    /// <param name="body">The matrix and the generation options.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created variants and the counts.</returns>
    [HttpPost("{parentId:guid}/variants/generate", Name = "inventory.products.variants.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GeneratedVariantsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(Guid parentId, [FromBody] JsonElement body, [FromServices] IValidator<GenerateProductVariantsCommand> validator, CancellationToken cancellationToken)
    {
        var payload = GenerateVariantsPayload.Parse(body, parentId);
        var result = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.generated", "Product variants generated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Gets a variant with its calculated stock.
    /// </summary>
    /// <param name="variantId">The variant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variant and its stock.</returns>
    [HttpGet("variants/{variantId:guid}", Name = "inventory.products.variants.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductVariantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid variantId, CancellationToken cancellationToken)
    {
        var variant = await mediator.Send(new GetProductVariantQuery(variantId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.retrieved", "Product variant retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(variant, message));
    }

    /// <summary>
    /// Updates the supplied fields of a variant.
    /// </summary>
    /// <param name="variantId">The variant.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated variant.</returns>
    [HttpPut("variants/{variantId:guid}", Name = "inventory.products.variants.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductVariantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid variantId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateProductVariantCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ProductVariantPayload.Parse(body);
        var variant = await mediator.Send(await payload.EnsureTypesAsync(payload.ToUpdateCommand(variantId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.updated", "Product variant updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(variant, message));
    }

    /// <summary>
    /// Deletes a variant that nothing refers to.
    /// </summary>
    /// <param name="variantId">The variant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("variants/{variantId:guid}", Name = "inventory.products.variants.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid variantId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteProductVariantCommand(variantId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("catalog.variants.deleted", "Product variant deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
