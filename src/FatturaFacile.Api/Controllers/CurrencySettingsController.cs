// <copyright file="CurrencySettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Currencies.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The currency settings of the company, module "currencies" (Laravel "CurrencySettingsController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/currencies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CurrencySettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gives the functional currency, the active currencies, the alert threshold, the treatment of the unrealised gains, the VAT rate method and the revaluation accounts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet(Name = "settings.currencies.show")]
    [ModuleAccess(CurrencyRatesController.Module)]
    [ProducesResponseType<ApiResponse<CurrencySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCurrencySettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.currency_settings", "Currency settings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Saves the currency settings. The functional currency is always active. 409 when a currency with open items or balances is
    /// deactivated, or when a Swiss company changes its VAT rate method within three months. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The settings payload.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut(Name = "settings.currencies.update")]
    [ModuleAccess(CurrencyRatesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CurrencySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateCurrencySettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCurrencyPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.currency_settings_saved", "Currency settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
