// <copyright file="TenantReportSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Reports.TenantSettings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The company level settings of the scheduled ERP reports (Laravel "TenantReportSettingController"): every authenticated user
/// reads them, and the update needs write access to the module "system".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tenant-report-settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TenantReportSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the settings of the company (the defaults when none were saved).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("", Name = "tenant-report-settings.show")]
    [Authorize]
    [ProducesResponseType<ApiResponse<TenantReportSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetTenantReportSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.settings_retrieved", "Tenant report settings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>Creates or replaces the settings of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored settings.</returns>
    [HttpPut("", Name = "tenant-report-settings.update")]
    [ModuleAccess(EmailBlacklistController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantReportSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] UpdateTenantReportSettingsCommand body, CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.settings_saved", "Tenant report settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}
