// <copyright file="RmaEngineAnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RmaEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.RmaEngine.Analytics;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The analytics of the RMA engine: return rates by product, category, vendor and reason.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(RmaEngineModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RmaEngineAnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the return rates of a period.
    /// </summary>
    /// <param name="filters">The optional filters: from, to, legal entity, channel, supplier and product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analytics.</returns>
    [HttpGet("analytics/return-rates", Name = "rma_engine.analytics.return-rates")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<RmaReturnRatesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ReturnRates([FromQuery] RmaReturnRatesFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return RatesAsync(filters, cancellationToken);
    }

    private async Task<IActionResult> RatesAsync(RmaReturnRatesFilterQuery filters, CancellationToken cancellationToken)
    {
        var rates = await mediator.Send(filters.ToQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rates, message));
    }
}
