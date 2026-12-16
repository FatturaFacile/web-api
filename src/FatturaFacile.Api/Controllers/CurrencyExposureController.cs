// <copyright file="CurrencyExposureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Currencies.Exposure;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The currency exposure, module "currencies" (Laravel "CurrencyExposureController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/currencies/exposure")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CurrencyExposureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gives, per foreign currency, the open receivables, payables, bank and cash balances, their historical value, their value at the
    /// rate of the day and the unrealised gain or loss. A currency without a rate within the five day window is reported with
    /// "rate_missing" and no current value.
    /// </summary>
    /// <param name="asOf">The day, Y-m-d; today by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure.</returns>
    [HttpGet(Name = "currencies.exposure")]
    [ModuleAccess(CurrencyRatesController.Module)]
    [ProducesResponseType<ApiResponse<CurrencyExposureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show([FromQuery(Name = "as_of")] string? asOf, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCurrencyExposureQuery(asOf), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.currency_exposure", "Currency exposure", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
