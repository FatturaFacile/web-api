// <copyright file="FxHedgingExposureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FxHedging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Application.FxHedging.Sensitivity;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The net currency exposure with the hedge ratio, and the margin sensitivity simulation, module "treasury".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fx-hedging")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FxHedgingExposureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = FxHedgingController.Module;

    /// <summary>
    /// Computes the monthly net FX exposure against the active hedges, with the hedge ratio per bucket. Query: as_of, horizon_months (1 to 36) and
    /// currencies[].
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure matrix.</returns>
    [HttpGet("exposure", Name = "fx-hedging.exposure")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExposureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exposure(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.ExposureQuery(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.exposure_computed", "The exposure was computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Simulates the effect of shocks on foreign currencies (EUR/CHF, USD/CHF and any other pair) on the margin; nothing is saved. Query: as_of,
    /// horizon_months (1 to 36) and shocks[CUR] in percent, from -90 to 300.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    [HttpGet("sensitivity", Name = "fx-hedging.sensitivity")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SensitivityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sensitivity(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(FxHedgingPayload.SensitivityQuery(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fx_hedging.messages.sensitivity_computed", "The sensitivity was computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
