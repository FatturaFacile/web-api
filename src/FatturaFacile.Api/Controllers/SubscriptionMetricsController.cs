// <copyright file="SubscriptionMetricsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Metrics;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SaaS metrics and the revenue forecast of the subscriptions, module "subscriptions" (Laravel "MetricsController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionMetricsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the MRR and ARR, the movements of the MRR in a window, the churn, the ARPA and the LTV.</summary>
    /// <param name="asOf">The last day of the window (today when omitted).</param>
    /// <param name="windowDays">The days of the window, from 1 to 366 (30 when omitted).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metrics.</returns>
    [HttpGet("metrics", Name = "subscriptions.metrics")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<SubscriptionMetricsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Metrics([FromQuery(Name = "as_of")] DateOnly? asOf, [FromQuery(Name = "window_days")] int? windowDays, CancellationToken cancellationToken)
    {
        var metrics = await mediator.Send(new GetSubscriptionMetricsQuery(asOf, windowDays), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.metrics_retrieved", "Subscription metrics", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(metrics, message));
    }

    /// <summary>Gets the net amounts the live subscriptions will invoice per month at their current prices.</summary>
    /// <param name="months">The months, from 1 to 36 (12 when omitted).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The forecast.</returns>
    [HttpGet("forecast", Name = "subscriptions.forecast")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<SubscriptionForecastDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Forecast([FromQuery(Name = "months")] int? months, CancellationToken cancellationToken)
    {
        var forecast = await mediator.Send(new GetSubscriptionForecastQuery(months), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.forecast_retrieved", "Recurring revenue forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(forecast, message));
    }
}
