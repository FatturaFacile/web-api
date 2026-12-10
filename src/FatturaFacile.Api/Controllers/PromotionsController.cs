// <copyright file="PromotionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.Promotions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The time-bounded promotions (buy X get Y, free gift, bundle discount, cart value tier), module "pricing" (Laravel
/// "PromotionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/promotions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PromotionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "promotion";

    /// <summary>Lists the promotions as a grid page, newest first; the type and the active flag narrow the list.</summary>
    /// <param name="type">The type to keep.</param>
    /// <param name="isActive">The active flag to keep ("1", "true", "0" or "false").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of promotions, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.promotions.index")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PromotionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "type")] string? type,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken)
    {
        var query = new ListPromotionsQuery(GridRequestReader.Read(Request.Query), type, isActive);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a promotion. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created promotion.</returns>
    [HttpPost("", Name = "pricing.promotions.store")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PromotionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.PromotionAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var promotion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("pricing.promotions.show", new { id = promotion.Id, version = "1" }, ApiResponse.Success(promotion, message));
    }

    /// <summary>Gets a promotion.</summary>
    /// <param name="id">The promotion identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotion.</returns>
    [HttpGet("{id:guid}", Name = "pricing.promotions.show")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<PromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var promotion = await mediator.Send(new GetPromotionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(promotion, message));
    }

    /// <summary>Updates the supplied fields of a promotion.</summary>
    /// <param name="id">The promotion identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated promotion.</returns>
    [HttpPut("{id:guid}", Name = "pricing.promotions.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.PromotionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var promotion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(promotion, message));
    }

    /// <summary>Deletes a promotion.</summary>
    /// <param name="id">The promotion identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "pricing.promotions.destroy")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePromotionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
