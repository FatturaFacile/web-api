// <copyright file="WmsScanSyncSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.ScanSync;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The company-wide conflict policy of the offline scan sync, module "wms" (Laravel "ScanSyncSettingController"). A scanner profile
/// can override it for the devices that use it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/sync/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsScanSyncSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the policy applied to a refused offline event: manual, server_wins, last_write_wins or merge_quantities.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings with the available policies.</returns>
    [HttpGet("", Name = "wms.sync.settings.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScanSyncSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetScanSyncSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scan_sync_settings_retrieved", "Offline sync settings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>Sets the company-wide conflict policy of the offline sync.</summary>
    /// <param name="body">The policy.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings after the change.</returns>
    [HttpPut("", Name = "wms.sync.settings.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScanSyncSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateScanSyncSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.SyncSettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scan_sync_settings_updated", "Offline sync settings updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }
}
