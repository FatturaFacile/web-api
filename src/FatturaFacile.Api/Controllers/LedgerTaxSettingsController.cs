// <copyright file="LedgerTaxSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.TaxSettings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The VAT settings of the tenant (Laravel "VatTaxSettingController", module "ledger"): periodicity, regime, the accounts of the
/// settlement and the data of the declarant. Both calls need the owner, admin or accountant role of the tenant (403 otherwise).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/tax-settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerTaxSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the VAT settings; a tenant that never saved them gets the defaults.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet(Name = "general-ledger.tax-settings.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<VatTaxSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetVatTaxSettingQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.tax_settings_retrieved", "VAT settings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>
    /// Changes the VAT settings: only the fields that are sent are changed; the first update creates the settings.
    /// </summary>
    /// <param name="body">The settings fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings as they are now.</returns>
    [HttpPut(Name = "general-ledger.tax-settings.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatTaxSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateVatTaxSettingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await VatTaxSettingPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.tax_settings_updated", "VAT settings updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}
