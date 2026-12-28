// <copyright file="ForecastingLiquidityController.cs" company="Fattura Facile">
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

/// <summary>Liquidity projections and the payment behaviour they rest on.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ForecastingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ForecastingLiquidityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The chart series of the latest run, or of a named one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("liquidity/confidence-bands", Name = "forecasting.liquidity.confidence-bands")]
    [ModuleAccess(ForecastingRoutes.Module)]
    [ProducesResponseType<ApiResponse<ConfidenceBandsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfidenceBands(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new GetConfidenceBandsQuery(query.ReadGuid("run_id"), query.ReadInt("horizon_days")),
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("bandsLoaded", "Confidence bands retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Projects the daily cash balance; "preview" computes without storing.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("liquidity/simulate", Name = "forecasting.liquidity.simulate")]
    [ModuleAccess(ForecastingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LiquidityRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Simulate(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SimulateLiquidityCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ForecastingPayload.ReadSimulateAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("liquiditySimulated", "Liquidity simulated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The payment behaviour of the customers, the worst first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("payment-models", Name = "forecasting.payment-models.index")]
    [ModuleAccess(ForecastingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentBehaviorDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PaymentModels(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPaymentModelsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("paymentModelsListed", "Payment models retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Trains the payment models and dates the open receivables.</summary>
    /// <param name="body">The request body; may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("payment-models/train", Name = "forecasting.payment-models.train")]
    [ModuleAccess(ForecastingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TrainResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Train(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<TrainPaymentModelsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ForecastingPayload.ReadTrainAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("paymentModelsTrained", "Payment models trained", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(ForecastingRoutes.Messages + key, fallback, cancellationToken);
}
