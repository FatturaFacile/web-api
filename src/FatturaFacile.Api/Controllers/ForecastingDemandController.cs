// <copyright file="ForecastingDemandController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Forecasting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Forecasting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>SKU demand forecasts, their accuracy and the replenishment rules that follow from them.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ForecastingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ForecastingDemandController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The latest forecast of every product and warehouse.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("demand/forecasts", Name = "forecasting.demand.forecasts")]
    [ModuleAccess(ForecastingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DemandRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Forecasts(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListDemandForecastsQuery(query.ReadGuid("product_id"), query.ReadGuid("warehouse_id"), query.ReadText("search")),
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("forecastsListed", "Forecasts retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>MAPE and WAPE of the forecasts of closed periods.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("demand/accuracy", Name = "forecasting.demand.accuracy")]
    [ModuleAccess(ForecastingRoutes.Module)]
    [ProducesResponseType<ApiResponse<AccuracyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accuracy(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new GetForecastAccuracyQuery(query.ReadGuid("product_id"), query.ReadGuid("warehouse_id"), query.ReadText("search")),
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("accuracyLoaded", "Accuracy retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Forecasts the demand of the products with sales.</summary>
    /// <param name="body">The request body; may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("demand/generate", Name = "forecasting.demand.generate")]
    [ModuleAccess(ForecastingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SkuDemandForecastDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Generate(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<GenerateDemandForecastCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ForecastingPayload.ReadGenerateAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("demandForecasted", "Demand forecasted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Writes the recommended thresholds to the reorder rules and the planning items.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("demand/apply-reorder-rules", Name = "forecasting.demand.apply-reorder-rules")]
    [ModuleAccess(ForecastingRoutes.WmsModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AppliedReorderRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ApplyReorderRules(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApplyReorderRulesCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ForecastingPayload.ReadApplyAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reorderRulesApplied", "Reorder rules applied", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(ForecastingRoutes.Messages + key, fallback, cancellationToken);
}
