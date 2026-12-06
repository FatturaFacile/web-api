// <copyright file="ProcurementAnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchasing analytics of the procurement module (Laravel "ProcurementAnalyticsController"): spend, open orders and price
/// variance.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/analytics")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementAnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Sums the committed spend of a period (the start of the year to today by default) by supplier, category or cost centre.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spend rows, the largest first.</returns>
    [HttpGet("spend", Name = "procurement.analytics.spend")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SpendRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Spend([FromServices] IValidator<GetProcurementSpendQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ProcurementPeriodPayload.Parse(Request.Query, body: null)
            .EnsureAsync(input => new GetProcurementSpendQuery(input), validator, cancellationToken)
            .ConfigureAwait(false);
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.analytics_spend_retrieved", "Purchase spend retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Lists the orders that still wait for goods with the value left to receive.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open orders, by expected delivery day.</returns>
    [HttpGet("open-orders", Name = "procurement.analytics.open-orders")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OpenOrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> OpenOrders(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new GetProcurementOpenOrdersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.analytics_open_orders_retrieved", "Open orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Compares the prices ordered in a period (the start of the year to today by default) with the list prices.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per catalogue entry.</returns>
    [HttpGet("price-variance", Name = "procurement.analytics.price-variance")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PriceVarianceRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PriceVariance([FromServices] IValidator<GetProcurementPriceVarianceQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ProcurementPeriodPayload.Parse(Request.Query, body: null)
            .EnsureAsync(input => new GetProcurementPriceVarianceQuery(input), validator, cancellationToken)
            .ConfigureAwait(false);
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.analytics_price_variance_retrieved", "Price variance retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }
}
