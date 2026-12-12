// <copyright file="RebatePromotionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Promotions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The trade promotions with a date range, module "rebates" (Laravel "PromotionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates/promotions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebatePromotionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the promotions, the latest start first. The "state" filter (active, scheduled, expired, inactive) is evaluated on the day "on"
    /// (yyyy-MM-dd, today by default).
    /// </summary>
    /// <param name="state">The state to keep.</param>
    /// <param name="on">The day the state is evaluated on.</param>
    /// <param name="productId">The product to keep.</param>
    /// <param name="contactId">The customer to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of promotions, or the distinct values of a column.</returns>
    [HttpGet("", Name = "rebates.promotions.index")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebatePromotionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "state")] string? state,
        [FromQuery(Name = "on")] string? on,
        [FromQuery(Name = "product_id")] string? productId,
        [FromQuery(Name = "contact_id")] string? contactId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRebatePromotionsQuery(GridRequestReader.Read(Request.Query), state, on, productId, contactId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("rebates.messages.promotions_retrieved", "Promotions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a promotion: a percentage (up to 100) or fixed discount valid from "starts_on" to "ends_on", optionally for one product, one
    /// customer and a minimum quantity. The code is unique in the company. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The promotion.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the promotion.</returns>
    [HttpPost("", Name = "rebates.promotions.store")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebatePromotionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRebatePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RebatesPayload.CreatePromotionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var promotion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.promotion_created", "Promotion created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(promotion, message));
    }

    /// <summary>Shows a promotion.</summary>
    /// <param name="id">The promotion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotion as it is now.</returns>
    [HttpGet("{id:guid}", Name = "rebates.promotions.show")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<RebatePromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var promotion = await mediator.Send(new GetRebatePromotionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.promotion_retrieved", "Promotion retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(promotion, message));
    }

    /// <summary>Changes a promotion, or switches it on and off with "is_active". Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The promotion.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotion as it is now.</returns>
    [HttpPut("{id:guid}", Name = "rebates.promotions.update")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebatePromotionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRebatePromotionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RebatesPayload.UpdatePromotionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var promotion = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.promotion_updated", "Promotion updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(promotion, message));
    }

    /// <summary>Deletes a promotion (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The promotion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "rebates.promotions.destroy")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRebatePromotionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
