// <copyright file="LedgerPayrollSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payroll accounts of the tenant (Laravel "PayrollLedgerController@showSettings" and "@updateSettings", module "ledger"): where the
/// payroll runs are posted. Both calls need accounting access (Laravel policy "manageSettings").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/payroll-settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerPayrollSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the payroll accounts; a tenant that never saved them gets empty settings.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet(Name = "general-ledger.payroll-settings.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<PayrollLedgerSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetPayrollLedgerSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.payroll_settings_retrieved", "Payroll settings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>
    /// Changes the payroll accounts: only the fields that are sent are changed; a null account clears the field. The first update creates
    /// the settings.
    /// </summary>
    /// <param name="body">The settings fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings as they are now.</returns>
    [HttpPut(Name = "general-ledger.payroll-settings.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollLedgerSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdatePayrollLedgerSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollSettingsPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.payroll_settings_updated", "Payroll settings updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}
