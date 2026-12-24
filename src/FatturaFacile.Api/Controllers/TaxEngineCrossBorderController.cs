// <copyright file="TaxEngineCrossBorderController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The cross-border figures and reference rates of the international tax engine (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxEngineCrossBorderController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = TaxEngineDeterminationController.Module;

    /// <summary>Gets the cross-border revenue by country with the OSS and mail-order threshold progress.</summary>
    /// <param name="year">The year; the current one when not sent.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("cross-border/summary", Name = "tax-engine.cross-border.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CrossBorderSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary([FromQuery] int? year, [FromQuery] int? quarter, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrossBorderSummaryQuery(year, quarter), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the cross-border settings of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings", Name = "tax-engine.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxSettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the cross-border settings; only the values that are sent change.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved settings.</returns>
    [HttpPut("settings", Name = "tax-engine.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, [FromServices] IValidator<SaveTaxSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.settings_saved", "The cross-border settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores euro reference rates. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rates stored.</returns>
    [HttpPost("exchange-rates", Name = "tax-engine.exchange-rates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExchangeRatesStoredDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportRates([FromBody] JsonElement body, [FromServices] IValidator<ImportExchangeRatesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.RatesAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.rates_stored", "The exchange rates were stored.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
