// <copyright file="ExchangeRatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Exchange rate synchronization (Laravel "SettingsController@syncExchangeRates", module "system", platform admins).
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/exchange-rates")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
[RequireTenantContext]
public sealed class ExchangeRatesController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// The module guarding the synchronization.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Copies the latest central bank rates into the active tenant. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The day of the rates and the number of pairs stored; 502 when the feed is unavailable.</returns>
    [HttpPost("sync", Name = "settings.exchange-rates.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SyncExchangeRatesResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Sync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncExchangeRatesCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, "Exchange rates synchronized successfully with central bank references"));
    }
}
