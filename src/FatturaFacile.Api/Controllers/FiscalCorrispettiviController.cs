// <copyright file="FiscalCorrispettiviController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Daily takings of the point of sale.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalCorrispettiviController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The takings of a day by VAT rate.</summary>
    /// <param name="date">The day, as yyyy-MM-dd.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("corrispettivi/daily/{date}", Name = "api.v1.fiscal-retail.corrispettivi.daily")]
    [ProducesResponseType<ApiResponse<DailyCorrispettiviDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Daily(string date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDailyCorrispettiviQuery(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.daily_retrieved", "Daily corrispettivi retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Freezes the totals of a day.</summary>
    /// <param name="date">The day, as yyyy-MM-dd.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("corrispettivi/daily/{date}/close", Name = "api.v1.fiscal-retail.corrispettivi.close")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CorrispettiviRowDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(string date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseCorrispettiviDayCommand(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.day_closed", "Corrispettivi day closed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>The register of a month.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("corrispettivi/register", Name = "api.v1.fiscal-retail.corrispettivi.register")]
    [ProducesResponseType<ApiResponse<CorrispettiviRegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromQuery] int? year, [FromQuery] int? month, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCorrispettiviRegisterQuery(year, month), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.register_retrieved", "Corrispettivi register retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
