// <copyright file="WmsSlottingRecommendationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.SlottingRecommendations;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The slotting recommendations of the company, module "wms" (Laravel "SlottingRecommendationController" and "SlottingActionController"):
/// list and show, generate the proposals of a warehouse, accept (which creates a move task) or reject one.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/slotting-recommendations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsSlottingRecommendationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the slotting recommendations, newest first.</summary>
    /// <param name="filters">The filters: warehouse, status, class and stock item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of recommendations, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.slotting-recommendations.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlottingRecommendationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] SlottingRecommendationFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Shows a slotting recommendation with its item and bins.</summary>
    /// <param name="id">The recommendation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recommendation with its item and bins.</returns>
    [HttpGet("{id:guid}", Name = "wms.slotting-recommendations.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<SlottingRecommendationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var recommendation = await mediator.Send(new GetSlottingRecommendationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.slotting_recommendation_retrieved", "Slotting recommendation retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(recommendation, message));
    }

    /// <summary>
    /// Analyses the picks of a warehouse over a period and replaces its pending recommendations with the moves the analysis proposes. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse and the period (7 to 365 days, 30 by default).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals of the analysis and the new recommendations.</returns>
    [HttpPost("generate", Name = "wms.slotting-recommendations.generate")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlottingGenerationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate([FromBody] JsonElement body, [FromServices] IValidator<GenerateSlottingRecommendationsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.GenerateSlottingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.slotting_recommendations_generated", "Slotting recommendations generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Accepts a pending recommendation: a move task is created for the stock the item still has in the source bin. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The recommendation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recommendation as it is now.</returns>
    [HttpPost("{id:guid}/accept", Name = "wms.slotting-recommendations.accept")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlottingRecommendationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Accept(Guid id, CancellationToken cancellationToken) =>
        DecideAsync(id, SlottingDecision.Accept, "wms.messages.slotting_recommendation_accepted", "Slotting recommendation accepted", cancellationToken);

    /// <summary>Rejects a pending recommendation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The recommendation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recommendation as it is now.</returns>
    [HttpPost("{id:guid}/reject", Name = "wms.slotting-recommendations.reject")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlottingRecommendationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken) =>
        DecideAsync(id, SlottingDecision.Reject, "wms.messages.slotting_recommendation_rejected", "Slotting recommendation rejected", cancellationToken);

    private async Task<IActionResult> ListAsync(SlottingRecommendationFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListSlottingRecommendationsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.Status, filters.AbcClass, filters.StockItemId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.slotting_recommendations_retrieved", "Slotting recommendations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> DecideAsync(Guid id, SlottingDecision decision, string key, string fallback, CancellationToken cancellationToken)
    {
        var recommendation = await mediator.Send(new DecideSlottingRecommendationCommand(id, decision), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(recommendation, message));
    }
}
